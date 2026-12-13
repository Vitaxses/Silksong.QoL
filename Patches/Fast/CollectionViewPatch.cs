using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace QoL.Patches.Fast;

[HarmonyPatch(typeof(CollectionViewBoard), nameof(CollectionViewBoard.NewItemsAppear), MethodType.Enumerator)]
static class CollectionViewBoardPatch
{
    [HarmonyWrapSafe, HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);

        matcher.MatchForward(false, new CodeMatch(OpCodes.Ldarg_0), new CodeMatch(OpCodes.Ldfld), new CodeMatch(OpCodes.Ldc_I4_1), 
            new CodeMatch(i => i.opcode == OpCodes.Stfld && i.operand is FieldInfo f && f.Name == "isWaitingForScroll")).ThrowIfInvalid("1");

        var start = matcher.Pos;

        matcher.MatchForward(false, new CodeMatch(i => i.opcode == OpCodes.Callvirt && i.operand is MethodInfo m && m.Name == nameof(InventoryItemGrid.ScrollTo))).ThrowIfInvalid("2");

        var end = matcher.Pos;

        matcher.Advance(start - end);
        while (matcher.Pos <= end)
            matcher.SetAndAdvance(OpCodes.Nop, null);

        foreach (var instruction in matcher.InstructionEnumeration())
        {
            if (instruction.opcode == OpCodes.Ldfld && instruction.operand is FieldInfo f && f.Name == nameof(CollectionViewBoard.newItemAppearOffset))
                yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(CollectionViewBoardPatch), nameof(GetNewItemAppearOffset)));
            else 
                yield return instruction;
        }
    }

    static float GetNewItemAppearOffset(CollectionViewBoard board)
    {
        return Configs.FastUI.Value ? 0f : board.newItemAppearOffset;
    }
}
