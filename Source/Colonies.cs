using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using RimworldMultiplayer.Api;
using Verse;
using Verse.AI;

namespace IsekaiDungeonsMultiplayer;

/// <summary>
/// Dungeon ticks ask Faction.OfPlayer. With separate colonies that is only the
/// host colony, so a guest party would not wake rooms, would not open doors as
/// delvers, would not be evacuated, and would be left behind when a floor closes.
/// Comparisons are rewritten whenever the other side is already a faction, not
/// only when that faction came from Pawn.Faction.
/// </summary>
internal static class Colonies
{
    static readonly MethodInfo HostileTo = AccessTools.Method(typeof(FactionUtility), nameof(FactionUtility.HostileTo), new[] { typeof(Faction), typeof(Faction) })
        ?? throw new MissingMethodException("FactionUtility.HostileTo");
    static readonly MethodInfo MakeCaravan = AccessTools.Method(typeof(CaravanMaker), nameof(CaravanMaker.MakeCaravan))
        ?? throw new MissingMethodException("CaravanMaker.MakeCaravan");
    static readonly MethodInfo SpawnedInFaction = AccessTools.Method(typeof(MapPawns), nameof(MapPawns.SpawnedPawnsInFaction))
        ?? throw new MissingMethodException("MapPawns.SpawnedPawnsInFaction");
    static readonly MethodInfo PrisonerOfColony = AccessTools.PropertyGetter(typeof(Pawn), nameof(Pawn.IsPrisonerOfColony))
        ?? throw new MissingMethodException("Pawn.IsPrisonerOfColony");
    static readonly MethodInfo FreeColonistsSpawned = AccessTools.PropertyGetter(typeof(MapPawns), nameof(MapPawns.FreeColonistsSpawned))
        ?? throw new MissingMethodException("MapPawns.FreeColonistsSpawned");
    static readonly MethodInfo FreeColonistsSpawnedCount = AccessTools.PropertyGetter(typeof(MapPawns), nameof(MapPawns.FreeColonistsSpawnedCount))
        ?? throw new MissingMethodException("MapPawns.FreeColonistsSpawnedCount");
    static readonly MethodInfo FreeColonistsCount = AccessTools.PropertyGetter(typeof(MapPawns), nameof(MapPawns.FreeColonistsCount))
        ?? throw new MissingMethodException("MapPawns.FreeColonistsCount");
    static readonly MethodInfo TargetsHostileToColony = AccessTools.PropertyGetter(typeof(AttackTargetsCache), nameof(AttackTargetsCache.TargetsHostileToColony))
        ?? throw new MissingMethodException("AttackTargetsCache.TargetsHostileToColony");
    static readonly MethodInfo OfPlayer = AccessTools.PropertyGetter(typeof(Faction), nameof(Faction.OfPlayer))
        ?? throw new MissingMethodException("Faction.OfPlayer");

    internal static bool Separate =>
        Multiplayer.InSession && Find.FactionManager is { } factions &&
        factions.AllFactionsListForReading.Count(f => f.IsPlayer) > 1;

    internal static IEnumerable<Faction> PlayerColonies()
    {
        var factions = Find.FactionManager?.AllFactionsListForReading;
        if (factions == null) yield break;
        foreach (var faction in factions)
        {
            if (faction is { IsPlayer: true })
                yield return faction;
        }
    }

    internal static bool IsPlayerColony(Faction? faction) =>
        faction != null && (Separate ? faction.IsPlayer : faction == Faction.OfPlayer);

    internal static bool HostileToAnyColony(Faction? faction)
    {
        if (faction == null) return false;
        if (!Separate) return faction.HostileTo(Faction.OfPlayer);
        foreach (var colony in PlayerColonies())
        {
            if (faction.HostileTo(colony))
                return true;
        }
        return false;
    }

    internal static bool PrisonerOfAnyColony(Pawn? pawn)
    {
        if (pawn == null) return false;
        if (!Separate) return pawn.IsPrisonerOfColony;
        return pawn.IsPrisoner && IsPlayerColony(pawn.HostFaction);
    }

    internal static List<Pawn> ColonyPawns(MapPawns? pawns, Faction? faction)
    {
        if (pawns == null) return new List<Pawn>();
        if (!Separate || faction != Faction.OfPlayer)
            return pawns.SpawnedPawnsInFaction(faction);

        var list = new List<Pawn>();
        foreach (var colony in PlayerColonies())
            list.AddRange(pawns.SpawnedPawnsInFaction(colony));
        return list;
    }

    internal static List<Pawn> ColonyFreeColonistsSpawned(MapPawns? pawns)
    {
        if (pawns == null) return new List<Pawn>();
        if (!Separate) return pawns.FreeColonistsSpawned;
        var list = new List<Pawn>();
        foreach (var pawn in pawns.AllPawnsSpawned)
        {
            if (pawn is { Dead: false, IsFreeColonist: true } && IsPlayerColony(pawn.Faction))
                list.Add(pawn);
        }
        return list;
    }

    internal static int ColonyFreeColonistsSpawnedCount(MapPawns? pawns) =>
        ColonyFreeColonistsSpawned(pawns).Count;

    internal static int ColonyFreeColonistsCount(MapPawns? pawns)
    {
        if (pawns == null) return 0;
        if (!Separate) return pawns.FreeColonistsCount;
        int n = 0;
        foreach (var pawn in pawns.AllPawns)
        {
            if (pawn is { Dead: false, IsFreeColonist: true } && IsPlayerColony(pawn.Faction))
                n++;
        }
        return n;
    }

    internal static HashSet<IAttackTarget> ColonyHostileTargets(AttackTargetsCache? cache)
    {
        if (cache == null) return new HashSet<IAttackTarget>();
        if (!Separate) return cache.TargetsHostileToColony;
        var set = new HashSet<IAttackTarget>();
        foreach (var colony in PlayerColonies())
        {
            foreach (var target in cache.TargetsHostileToFaction(colony))
                set.Add(target);
        }
        return set;
    }

    internal static Faction ColonyForPawns(IEnumerable<Pawn>? pawns)
    {
        if (pawns != null)
        {
            foreach (var pawn in pawns)
            {
                if (pawn?.Faction is { IsPlayer: true } colony)
                    return colony;
            }
        }
        return Faction.OfPlayer;
    }

    internal static Caravan MakeColonyCaravan(IEnumerable<Pawn> pawns, Faction faction, PlanetTile tile, bool addToWorldPawnsIfNotAlready)
    {
        var list = pawns as List<Pawn> ?? pawns.ToList();
        Faction colony = Separate ? ColonyForPawns(list) : faction;
        return CaravanMaker.MakeCaravan(list, colony, tile, addToWorldPawnsIfNotAlready);
    }

    internal static Map? HomeMapFor(Map? siteMap)
    {
        Faction? colony = null;
        if (siteMap != null)
        {
            foreach (var pawn in siteMap.mapPawns.AllPawnsSpawned)
            {
                if (pawn?.Faction is { IsPlayer: true } found)
                {
                    colony = found;
                    break;
                }
            }
        }
        if (colony != null)
        {
            foreach (var map in Find.Maps)
            {
                if (map.IsPlayerHome && map.mapPawns.AllPawnsSpawned.Any(p => p.Faction == colony))
                    return map;
            }
        }
        return Find.AnyPlayerHomeMap;
    }

    internal static void Install(Assembly dungeon, Harmony harmony)
    {
        var compare = new HarmonyMethod(typeof(Colonies), nameof(RewritePlayerReads));
        int patched = 0;
        foreach (var type in dungeon.GetTypes())
        {
            if (type.Namespace == null || !type.Namespace.StartsWith("IsekaiDungeons", StringComparison.Ordinal))
                continue;
            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (method.IsAbstract || method.ContainsGenericParameters) continue;
                try
                {
                    var body = PatchProcessor.GetOriginalInstructions(method).ToList();
                    if (!TouchesColonyApi(body)) continue;
                    harmony.Patch(method, transpiler: compare);
                    patched++;
                }
                catch (Exception e)
                {
                    Log.Warning(Bind.Log + "Colony patch skipped " + type.Name + "." + method.Name + ": " + e.Message);
                }
            }
        }
        Log.Message(Bind.Log + "Separate-colony checks installed on " + patched + " dungeon methods.");
    }

    static bool TouchesColonyApi(List<CodeInstruction> body) =>
        body.Any(i =>
            i.Calls(OfPlayer) ||
            i.Calls(SpawnedInFaction) ||
            i.Calls(PrisonerOfColony) ||
            i.Calls(FreeColonistsSpawned) ||
            i.Calls(FreeColonistsSpawnedCount) ||
            i.Calls(FreeColonistsCount) ||
            i.Calls(TargetsHostileToColony) ||
            i.Calls(MakeCaravan));

    static IEnumerable<CodeInstruction> RewritePlayerReads(IEnumerable<CodeInstruction> source)
    {
        var code = source.ToList();
        for (int i = 0; i < code.Count; i++)
        {
            var instruction = code[i];
            if (instruction.Calls(SpawnedInFaction))
            {
                yield return Replace(instruction, nameof(ColonyPawns));
                continue;
            }
            if (instruction.Calls(PrisonerOfColony))
            {
                yield return Replace(instruction, nameof(PrisonerOfAnyColony));
                continue;
            }
            if (instruction.Calls(FreeColonistsSpawned))
            {
                yield return Replace(instruction, nameof(ColonyFreeColonistsSpawned));
                continue;
            }
            if (instruction.Calls(FreeColonistsSpawnedCount))
            {
                yield return Replace(instruction, nameof(ColonyFreeColonistsSpawnedCount));
                continue;
            }
            if (instruction.Calls(FreeColonistsCount))
            {
                yield return Replace(instruction, nameof(ColonyFreeColonistsCount));
                continue;
            }
            if (instruction.Calls(TargetsHostileToColony))
            {
                yield return Replace(instruction, nameof(ColonyHostileTargets));
                continue;
            }
            if (instruction.Calls(MakeCaravan))
            {
                yield return Replace(instruction, nameof(MakeColonyCaravan));
                continue;
            }
            if (instruction.Calls(OfPlayer) && i + 1 < code.Count)
            {
                var next = code[i + 1];
                if (next.Calls(HostileTo))
                {
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(Colonies), nameof(HostileToAnyColony)))
                        .MoveLabelsFrom(instruction).MoveBlocksFrom(instruction);
                    i++;
                    continue;
                }
                // Retire and gate evacuation compare a pawn or corpse faction
                // with Faction.OfPlayer. The getter can sit behind a null check.
                if (ReadsFaction(code, i) &&
                    (next.opcode == OpCodes.Beq || next.opcode == OpCodes.Beq_S ||
                     next.opcode == OpCodes.Bne_Un || next.opcode == OpCodes.Bne_Un_S))
                {
                    yield return Replace(instruction, nameof(IsPlayerColony));
                    bool equal = next.opcode == OpCodes.Beq || next.opcode == OpCodes.Beq_S;
                    yield return new CodeInstruction(equal ? OpCodes.Brtrue : OpCodes.Brfalse, next.operand)
                        .MoveLabelsFrom(next).MoveBlocksFrom(next);
                    i++;
                    continue;
                }
                if (next.opcode == OpCodes.Ceq)
                {
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(Colonies), nameof(IsPlayerColony)))
                        .MoveLabelsFrom(instruction).MoveBlocksFrom(instruction).MoveLabelsFrom(next).MoveBlocksFrom(next);
                    i++;
                    continue;
                }
            }
            yield return instruction;
        }
    }

    static bool ReadsFaction(List<CodeInstruction> code, int ofPlayerIndex)
    {
        for (int i = ofPlayerIndex - 1; i >= 0 && i >= ofPlayerIndex - 8; i--)
        {
            if (code[i].operand is MethodInfo getter &&
                getter.Name is "get_Faction" or "get_HostFaction")
                return true;
            if (code[i].opcode == OpCodes.Call || code[i].opcode == OpCodes.Callvirt ||
                code[i].opcode == OpCodes.Newobj)
                return false;
        }
        return false;
    }

    static CodeInstruction Replace(CodeInstruction original, string method) =>
        new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(Colonies), method))
            .MoveLabelsFrom(original).MoveBlocksFrom(original);
}
