using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace IsekaiDungeonsMultiplayer;

internal static class TowerClock
{
    static Type? dungeonParent;

    internal static void Install(Harmony harmony)
    {
        try
        {
            dungeonParent = Bind.Type("IsekaiDungeons.DungeonMapParent");
            var clocks = Bind.Type("ColonyTogether.ColonyClocks");
            var clock = Bind.Type("ColonyTogether.MapClock");
            if (dungeonParent == null || clocks == null || clock == null)
            {
                Bind.WarnMissing("DungeonMapParent / ColonyClocks / MapClock");
                return;
            }

            var ready = AccessTools.DeclaredMethod(clocks, "MapReady", new[] { typeof(Map), clock });
            if (ready == null || !ready.IsStatic)
            {
                Bind.WarnMissing("ColonyClocks.MapReady(Map, MapClock)");
                return;
            }

            harmony.Patch(ready, transpiler: new HarmonyMethod(typeof(TowerClock), nameof(UseTowerClock)));
            Log.Message(Bind.Log + "Tower v10 async clock hook installed.");
        }
        catch (Exception exception)
        {
            Log.Error(Bind.Log + "Tower v10 async clock hook failed: " + exception);
        }
    }

    // Only change the clock creation gate. MapReady still checks host/async mode,
    // preserves loaded ticks and transfers registered things to its own tick lists.
    static IEnumerable<CodeInstruction> UseTowerClock(IEnumerable<CodeInstruction> instructions)
    {
        var code = instructions.ToList();
        var getter = AccessTools.PropertyGetter(typeof(Map), nameof(Map.IsPocketMap));
        var reads = code.Where(i => i.Calls(getter)).ToArray();
        if (reads.Length != 1)
            throw new InvalidOperationException("Unexpected MapReady pocket-map check count: " + reads.Length);

        reads[0].opcode = OpCodes.Call;
        reads[0].operand = AccessTools.Method(typeof(TowerClock), nameof(UseParentClock));
        return code;
    }

    static bool UseParentClock(Map map)
    {
        if (!map.IsPocketMap) return false;
        var parent = map.PocketMapParent;
        // A gate always sets sourceMap. Keep that link for travel, but allow
        // MapReady to register the dungeon's own tick lists in async mode.
        if (parent == null || (parent.GetType() != dungeonParent &&
            (parent.sourceMap != null || !Bind.IsTowerOrDeepFloor(map))))
            return true;

        Log.Message(Bind.Log + $"Isekai async clock requested for map={map.uniqueID} parent={parent.ID}.");
        return false;
    }
}
