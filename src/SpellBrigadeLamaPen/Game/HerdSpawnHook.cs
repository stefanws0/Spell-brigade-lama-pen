namespace SpellBrigadeLamaPen.Game;

using System;
using System.Reflection;
using HarmonyLib;

/// <summary>
/// Tells <see cref="LamaWatcher"/> the moment the game spawns a herding objective, so the mod no longer has to search
/// the whole level for one every 2 s (each search walks every object the game has loaded: a dropped frame on a
/// slower PC). Only reads: the game's own method runs untouched. If the hook can't be put on, the watcher keeps
/// searching as before.
/// </summary>
internal static class HerdSpawnHook
{
    /// <summary>True when the hook is on.</summary>
    public static bool On { get; private set; }

    public static void Install()
    {
        try
        {
            var target = AccessTools.Method(typeof(HerdingObjectiveManager), "OnNetworkSpawn");
            if (target == null) throw new MissingMethodException(nameof(HerdingObjectiveManager), "OnNetworkSpawn");
            var postfix = typeof(HerdSpawnHook).GetMethod(nameof(Spawned), BindingFlags.Static | BindingFlags.NonPublic);
            new Harmony(Plugin.Guid).Patch(target, postfix: new HarmonyMethod(postfix));
            On = true;
            ModLog.Info("Herding objectives are noted as the game spawns them (no searching).");
        }
        catch (Exception ex)
        {
            ModLog.Warn($"No spawn hook for the herding objective ({ex.GetType().Name}: {ex.Message}); searching for it every 2 s instead.");
        }
    }

    private static void Spawned(HerdingObjectiveManager __instance)
    {
        try
        {
            LamaWatcher.ObjectiveSpawned(__instance);
        }
        catch
        {
            // never let the hook break the game's own spawn
        }
    }
}
