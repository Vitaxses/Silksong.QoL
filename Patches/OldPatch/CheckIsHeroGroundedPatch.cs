using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace QoL.Patches.OldPatch;

[HarmonyPatch(typeof(CheckIsCharacterGrounded))]
static class CheckIsHeroGroundedPatch
{
    [HarmonyPatch(nameof(CheckIsCharacterGrounded.DoAction)), HarmonyPrefix]
    static void Prefix(CheckIsCharacterGrounded __instance, ref bool __runOriginal)
    {
        if (!Configs.BeastBoosts.Value || !__instance.isHero || __instance.Fsm.FsmComponent is not { FsmName: "Nail Arts" })
            return;
            
        __runOriginal = false;

        if (__instance.hasRB && __instance.body.linearVelocity.y > 0.01f)
		{
			__instance.Event(__instance.NotGroundedEvent);
			return;
		}

		bool isGrounded = __instance.IsGrounded();
		__instance.StoreResult.Value = isGrounded;
		__instance.Event(isGrounded ? __instance.GroundedEvent : __instance.NotGroundedEvent);
    }

    [HarmonyPatch(nameof(CheckIsCharacterGrounded.IsGrounded)), HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Callvirt && instruction.operand is MethodInfo m && m.Name == nameof(HeroController.CheckTouchingGround))
            {
                yield return new(OpCodes.Pop);
                yield return new(OpCodes.Pop);
                yield return new(OpCodes.Callvirt, AccessTools.Method(typeof(CheckIsHeroGroundedPatch), nameof(IsGrounded)));
            }
            else yield return instruction;
        }
    }

    private static bool IsGrounded()
    {
        return HeroController.instance.CheckTouchingGround(forced: !Configs.BeastBoosts.Value);
    }
}