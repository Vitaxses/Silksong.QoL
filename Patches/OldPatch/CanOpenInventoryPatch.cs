/*using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace QoL.Patches.OldPatch;

[HarmonyPatch(typeof(HeroController), nameof(HeroController.CanOpenInventory))]
static class CanOpenInventoryPatch
{
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Ldfld && instruction.operand is FieldInfo f && f.Name == nameof(HeroControllerStates.isInCutsceneMovement))
            {
                yield return new(OpCodes.Pop);
                yield return new(OpCodes.Ldc_I4_0); // make sure to make this config related
            }

            else yield return instruction;
        }
    }
}*/