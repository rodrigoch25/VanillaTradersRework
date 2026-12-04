using SPTarkov.Server.Core.Models.Spt.Mod;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace VanillaTradersRework;

// SPT 4.1 replaced the AbstractModMetadata record with the IModMetadata interface.
public sealed class ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.ricardoschurhaus.vanillatradersrework";
    public string Name { get; init; } = "Vanilla Traders Rework";
    public string Author { get; init; } = "Ricardo Schurhaus";
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; } = new("1.1.0");
    public Range SptVersion { get; init; } = new("~4.1.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/MrChurros/VanillaTradersRework";
    public string License { get; init; } = "MIT";
}
