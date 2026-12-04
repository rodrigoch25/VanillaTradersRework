using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using IOPath = System.IO.Path;

namespace VanillaTradersRework;

// SPT 4.1: DatabaseService was removed (inject the TradersTable directly),
// IOnLoad.OnLoad() became OnLoadAsync(CancellationToken), and logging goes through ISptLogger.
[Injectable(TypePriority = OnLoadOrder.TraderRegistration + 999)]
public class Mod(ISptLogger<Mod> logger, TradersTable traders, ImageRouter imageRouter) : IOnLoad
{
    private readonly string _modAvatarPath = IOPath.Combine(
        IOPath.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!,
        "avatars"
    );

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (!Directory.Exists(_modAvatarPath))
        {
            logger.Warning($"[VanillaTradersRework] Avatars folder not found: {_modAvatarPath}");
            return Task.CompletedTask;
        }

        var replaced = 0;
        foreach (var (_, trader) in traders)
        {
            var avatarUrl = trader.Base?.Avatar;
            if (string.IsNullOrEmpty(avatarUrl))
            {
                continue;
            }

            // e.g. "/files/trader/avatar/59b91ca086f77469a81232e4.jpg" -> "59b91ca086f77469a81232e4.jpg"
            var customAvatarPath = IOPath.Combine(_modAvatarPath, IOPath.GetFileName(avatarUrl));
            if (File.Exists(customAvatarPath))
            {
                // The image router matches on the URL without its extension.
                var dot = avatarUrl.LastIndexOf('.');
                var routeKey = dot > 0 ? avatarUrl[..dot] : avatarUrl;
                imageRouter.AddRoute(routeKey, customAvatarPath);
                replaced++;
            }
            else
            {
                logger.Debug($"[VanillaTradersRework] No custom avatar for: {trader.Base?.Name}");
            }
        }

        logger.Success($"[VanillaTradersRework] Loaded, replaced {replaced} trader avatars.");
        return Task.CompletedTask;
    }
}
