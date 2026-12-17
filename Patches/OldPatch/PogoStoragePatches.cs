using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace QoL.Patches.OldPatch;

[HarmonyPatch]
static class PogoStoragePatches
{
    [HarmonyTargetMethods]
    static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(CogMultiHitter), nameof(CogMultiHitter.OnTriggerEnter2D));
        yield return AccessTools.Method(typeof(RangeAttacker), nameof(RangeAttacker.OnCustomDamageTriggerEntered));
        yield return AccessTools.Method(typeof(RangeAttackGroup), nameof(RangeAttackGroup.OnCustomDamageTriggerEntered));
    }

    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Callvirt && instruction.operand is MethodInfo m && (m.Name == nameof(HeroController.CancelAttack) || m.Name == nameof(HeroController.CancelDownspike)))
            {
                yield return new(OpCodes.Pop);
                yield return new(OpCodes.Call, AccessTools.Method(typeof(PogoStoragePatches), nameof(CancelDownspike)));
            } 
            
            else yield return instruction;
        }
    }

    private static void CancelDownspike()
    {
        if (Configs.PogoStorage.Value)
            return;

        HeroController.instance.CancelAttack();
        HeroController.instance.CancelDownspike();
    }
}