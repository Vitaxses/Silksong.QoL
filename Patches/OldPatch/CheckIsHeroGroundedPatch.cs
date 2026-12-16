namespace QoL.Patches.OldPatch;

[HarmonyPatch(typeof(CheckIsCharacterGrounded), nameof(CheckIsCharacterGrounded.DoAction))]
static class CheckIsHeroGroundedPatch
{
    [HarmonyPrefix]
    static void Prefix(CheckIsCharacterGrounded __instance, ref bool __runOriginal)
    {
        if (!Configs.BeastBoosts.Value || !__instance.isHero)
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
}