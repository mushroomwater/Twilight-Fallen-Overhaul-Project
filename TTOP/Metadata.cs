using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Models.Eft.Profile;

namespace TTOP;

/// <summary>
/// This is the replacement for the former package.json data. This is required for all mods.
///
/// This is where we define all the metadata associated with this mod.
/// You don't have to do anything with it, other than fill it out.
/// All properties must be overriden, properties you don't use may be left null.
/// It is read by the mod loader when this mod is loaded.
/// </summary>
public record ModMetadata : IModMetadata
{
    /// <summary>
    /// Any string can be used for a modId, but it should ideally be unique and not easily duplicated
    /// a 'bad' ID would be: "mymod", "mod1", "questmod"
    /// It is recommended (but not mandatory) to use the reverse domain name notation,
    /// see: https://docs.oracle.com/javase/tutorial/java/package/namingpkgs.html
    /// </summary>
    public string ModGuid { get; init; } = "com.sp-tarkov.TTOP";

    /// <summary>
    /// The name of your mod
    /// </summary>
    public string Name { get; init; } = "Total Tarkov Overhaul Project";

    /// <summary>
    /// Who created the mod (you!)
    /// </summary>
    public string Author { get; init; } = "mushroomwater";

    /// <summary>
    /// A list of people who helped you create the mod
    /// </summary>
    public List<string>? Contributors { get; init; }

    /// <summary>
    ///  The version of the mod, follows SEMVER rules (https://semver.org/)
    /// </summary>
    public SemanticVersioning.Version Version { get; init; } = new("0.0.1");

    /// <summary>
    /// What version of SPT is your mod made for, follows SEMVER rules (https://semver.org/)
    /// </summary>
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.0");

    /// <summary>
    /// ModIds that you know cause problems with your mod
    /// </summary>
    public List<string>? Incompatibilities { get; init; }

    /// <summary>
    /// ModIds your mod REQUIRES to function
    /// </summary>
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }

    /// <summary>
    /// Where to find your mod online
    /// </summary>
    public string? Url { get; init; } = "https://github.com/mushroomwater/Tarkov-Total-Overhaul-Project";

    /// <summary>
    /// What Licence does your mod use
    /// </summary>
    public string License { get; init; } = "MIT";

    public bool HasPrepatcher { get; init; } = false;
}

// We want to load after Preload is complete, so we set our type priority to that, plus 1.
[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class Logging() // We inject a logger for use inside our class, it must have the class inside the diamond <> brackets
    : IOnLoad // Implement the IOnLoad interface so that this mod can do something on server load
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var metadata = new ModMetadata();

        // Inform the server our mod has finished doing work
        return Task.CompletedTask;
    }
}

