using System.Text.Json;
using System.Text.Json.Serialization;

namespace StorkDrop.Contracts.Models;

/// <summary>
/// The type of a product, affecting how it is displayed and managed in StorkDrop. Backed by a free-text
/// string: an unrecognised installType is preserved verbatim and simply gets the default handling, instead
/// of making the whole manifest fail to deserialize and the product silently vanish from the feed. The
/// well-known values are exposed as static members; comparison is case-insensitive.
/// </summary>
[JsonConverter(typeof(InstallTypeJsonConverter))]
public readonly struct InstallType : IEquatable<InstallType>
{
    /// <summary>A plugin or module that extends another product.</summary>
    public static readonly InstallType Plugin = new("Plugin");

    /// <summary>A full application suite.</summary>
    public static readonly InstallType Suite = new("Suite");

    /// <summary>A bundle of multiple products.</summary>
    public static readonly InstallType Bundle = new("Bundle");

    /// <summary>An action-only product that runs plugin steps but does not install persistent files.</summary>
    public static readonly InstallType Executable = new("Executable");

    public InstallType(string value) => Value = value;

    /// <summary>The raw installType string exactly as written in the manifest.</summary>
    public string Value { get; }

    public bool IsPlugin => Equals(Plugin);
    public bool IsSuite => Equals(Suite);
    public bool IsBundle => Equals(Bundle);
    public bool IsExecutable => Equals(Executable);

    /// <summary>True when the value matches one of the install types StorkDrop has explicit handling for.</summary>
    public bool IsKnown => IsPlugin || IsSuite || IsBundle || IsExecutable;

    public bool Equals(InstallType other) =>
        string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is InstallType other && Equals(other);

    public override int GetHashCode() =>
        Value is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(Value);

    public override string ToString() => Value ?? string.Empty;

    public static bool operator ==(InstallType left, InstallType right) => left.Equals(right);

    public static bool operator !=(InstallType left, InstallType right) => !left.Equals(right);
}

public sealed class InstallTypeJsonConverter : JsonConverter<InstallType>
{
    public override InstallType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType == JsonTokenType.String)
            return new InstallType(reader.GetString() ?? string.Empty);

        // Tolerate anything that is not a plain string rather than throwing: an odd installType must
        // never take the whole manifest down with it.
        reader.Skip();
        return default;
    }

    public override void Write(
        Utf8JsonWriter writer,
        InstallType value,
        JsonSerializerOptions options
    ) => writer.WriteStringValue(value.Value);
}
