namespace QoL.Patches.Fast;

[HarmonyPatch(typeof(DialogueBox))]
public static class DialogueBoxPatch
{
    [HarmonyPatch(nameof(DialogueBox.Start))]
    [HarmonyWrapSafe, HarmonyPostfix]
    public static void Postfix_Start(DialogueBox __instance)
    {
        if (Configs.InstantText.Value == Configs.TextSpeed.Vanilla)
        {
            __instance.regularRevealSpeed = 65;
            __instance.fastRevealSpeed = 200;
            __instance.lineEndPause = __instance.firstOpenDelay = 0.1f;
            return;
        }

        var isInstant = Configs.InstantText.Value == Configs.TextSpeed.Instant;
        __instance.currentRevealSpeed = __instance.fastRevealSpeed *= isInstant ? 150 : 3;
        // __instance.animator.speed = 3f;
        
        if (isInstant)
            __instance.lineEndPause = __instance.firstOpenDelay = 0f;
    }

    
    [HarmonyPatch(nameof(DialogueBox.Update))]
    [HarmonyWrapSafe, HarmonyPostfix]
    private static void Postfix_Update(DialogueBox __instance)
    {
        if (Configs.InstantText.Value == Configs.TextSpeed.Vanilla)
            return;

        if (ManagerSingleton<InputHandler>.Instance.WasSkipButtonPressed)
		{
			__instance.AdvanceConversation();
		}
    }
}

[HarmonyPatch(typeof(DialogueYesNoBox), nameof(DialogueYesNoBox.Awake))]
public static class DialogueYesNoBoxPatch
{
    [HarmonyWrapSafe, HarmonyPostfix]
    public static void Postfix_Awake(DialogueYesNoBox __instance)
    {
        if (Configs.InstantText.Value == Configs.TextSpeed.Vanilla)
        {
            __instance.textRevealSpeed = 50f;
            __instance.animator.speed = 1f;
            return;
        }

        var isInstant = Configs.InstantText.Value == Configs.TextSpeed.Instant;
        __instance.textRevealSpeed = isInstant ? 250f : 100;
        //__instance.textRevealWait = 0.1f;
        __instance.animator.speed = isInstant ? 2f : 1.5f;
    }
}
