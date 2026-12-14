using System.Text;
using System.Text.Json;

namespace TheSingularityWorkshop.GrammarAi;

/// <summary>Encodes bounded, deterministic integer-first structural proposals.</summary>
/// <remarks>
/// The sole current proposal format uses tagged relationships:
/// [parent,slot,0,child] for a node, [parent,slot,1,protocolId,symbolId] for an external value.
/// Earlier untagged development payloads were never published and are not accepted.
/// External values are checked against a host-supplied resolver bound to the request's catalog snapshot.
/// </remarks>
public static class GrammarStructureProposalCodec
{
    /// <summary>Current tagged proposal wire-format version.</summary>
    public const uint CurrentWireVersion = 1;

    /// <summary>Serializes a validated structural instance into its bounded compact JSON proposal.</summary>
    /// <param name="instance">The structural instance to encode.</param>
    /// <returns>A deterministic compact JSON representation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="instance"/> is null.</exception>
    /// <exception cref="ArgumentException">The encoded proposal exceeds the configured size limit.</exception>
    public static string Serialize(GrammarStructureInstance instance)
    {
        ArgumentNullException.ThrowIfNull(instance);
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = false }))
        {
            writer.WriteStartObject();
            writer.WriteNumber("v", CurrentWireVersion);
            writer.WriteNumber("g", instance.Definition.Id);
            writer.WriteNumber("gv", instance.Definition.Version);
            writer.WriteStartArray("n");
            foreach (var node in instance.Nodes)
            {
                writer.WriteStartArray();
                writer.WriteNumberValue(node.Id);
                writer.WriteNumberValue(node.NodeDefinitionId);
                writer.WriteEndArray();
            }
            writer.WriteEndArray();
            writer.WriteStartArray("r");
            foreach (var relationship in instance.Relationships)
            {
                writer.WriteStartArray();
                writer.WriteNumberValue(relationship.ParentInstanceId);
                writer.WriteNumberValue(relationship.SlotId);
                if (relationship.IsExternal)
                {
                    var reference = relationship.ExternalReference!.Value;
                    writer.WriteNumberValue(1);
                    writer.WriteNumberValue(reference.ProtocolId);
                    writer.WriteNumberValue(reference.SymbolId);
                }
                else
                {
                    writer.WriteNumberValue(0);
                    writer.WriteNumberValue(relationship.ChildInstanceId);
                }
                writer.WriteEndArray();
            }
            writer.WriteEndArray();
            writer.WriteEndObject();
        }
        var json = Encoding.UTF8.GetString(stream.ToArray());
        if (json.Length > GrammarLimits.MaxProposalCharacters)
            throw new ArgumentException($"Serialized proposal exceeds {GrammarLimits.MaxProposalCharacters} characters.", nameof(instance));
        return json;
    }

    /// <summary>Deserializes a bounded proposal against the exact supplied grammar definition.</summary>
    /// <param name="json">The compact JSON proposal.</param>
    /// <param name="definition">The active definition whose identity and version must match.</param>
    /// <param name="externalReferenceResolver">Optional host resolver for qualified external references.</param>
    /// <returns>A validated structural instance.</returns>
    /// <exception cref="ArgumentNullException">The JSON or definition argument is null.</exception>
    /// <exception cref="ArgumentException">The proposal is malformed, oversized, incompatible, or structurally invalid.</exception>
    public static GrammarStructureInstance Deserialize(
        string json,
        GrammarStructureDefinition definition,
        IGrammarExternalReferenceResolver? externalReferenceResolver = null)
    {
        ArgumentNullException.ThrowIfNull(json);
        ArgumentNullException.ThrowIfNull(definition);
        if (json.Length > GrammarLimits.MaxProposalCharacters)
            throw new ArgumentException($"Proposal exceeds {GrammarLimits.MaxProposalCharacters} characters.", nameof(json));

        try
        {
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                throw new ArgumentException("A proposal must be a JSON object.", nameof(json));
            var propertyNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in root.EnumerateObject())
                if (!propertyNames.Add(property.Name))
                    throw new ArgumentException($"Duplicate proposal property '{property.Name}'.", nameof(json));
            if (propertyNames.Count != 5 || !propertyNames.SetEquals(["v", "g", "gv", "n", "r"]))
                throw new ArgumentException("A proposal must contain exactly v, g, gv, n, and r properties.", nameof(json));

            var wireVersion = root.GetProperty("v").GetUInt32();
            if (wireVersion != CurrentWireVersion)
                throw new ArgumentException($"Unsupported proposal wire version '{wireVersion}'.", nameof(json));
            var grammarId = root.GetProperty("g").GetUInt64();
            var grammarVersion = root.GetProperty("gv").GetUInt32();
            if (grammarId != definition.Id || grammarVersion != definition.Version)
                throw new ArgumentException($"Proposal definition {grammarId}@{grammarVersion} does not match active definition {definition.Id}@{definition.Version}.", nameof(json));

            var nodeArray = root.GetProperty("n");
            var relationshipArray = root.GetProperty("r");
            if (nodeArray.ValueKind != JsonValueKind.Array || relationshipArray.ValueKind != JsonValueKind.Array)
                throw new ArgumentException("Proposal n and r values must be arrays.", nameof(json));
            if (nodeArray.GetArrayLength() > GrammarLimits.MaxStructureInstances)
                throw new ArgumentException($"Proposal exceeds {GrammarLimits.MaxStructureInstances} node instances.", nameof(json));
            if (relationshipArray.GetArrayLength() > GrammarLimits.MaxStructureRelationships)
                throw new ArgumentException($"Proposal exceeds {GrammarLimits.MaxStructureRelationships} relationships.", nameof(json));

            var nodes = new List<GrammarNodeInstance>(nodeArray.GetArrayLength());
            foreach (var item in nodeArray.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Array || item.GetArrayLength() != 2)
                    throw new ArgumentException("Each n entry must be a two-integer tuple.", nameof(json));
                nodes.Add(new GrammarNodeInstance(item[0].GetUInt64(), item[1].GetUInt64()));
            }

            var relationships = new List<GrammarRelationship>(relationshipArray.GetArrayLength());
            foreach (var item in relationshipArray.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Array)
                    throw new ArgumentException("Each r entry must be an array tuple.", nameof(json));
                if (item.GetArrayLength() < 4)
                    throw new ArgumentException("Each r entry must contain a value tag and value.", nameof(json));
                var tag = item[2].GetByte();
                if (tag == 0 && item.GetArrayLength() == 4)
                    relationships.Add(new GrammarRelationship(item[0].GetUInt64(), item[1].GetUInt64(), item[3].GetUInt64()));
                else if (tag == 1 && item.GetArrayLength() == 5)
                    relationships.Add(new GrammarRelationship(item[0].GetUInt64(), item[1].GetUInt64(),
                        new GrammarProtocolReference(item[3].GetUInt64(), item[4].GetUInt64())));
                else
                    throw new ArgumentException("Each relationship must be a valid tagged node or external-reference tuple.", nameof(json));
            }

            return new GrammarStructureInstance(definition, nodes, relationships, externalReferenceResolver);
        }
        catch (JsonException exception)
        {
            throw new ArgumentException("Proposal is not valid bounded JSON.", nameof(json), exception);
        }
        catch (FormatException exception)
        {
            throw new ArgumentException("Proposal contains a value with an invalid integer representation.", nameof(json), exception);
        }
        catch (InvalidOperationException exception)
        {
            throw new ArgumentException("Proposal contains a value of an unexpected JSON type.", nameof(json), exception);
        }
    }
}
