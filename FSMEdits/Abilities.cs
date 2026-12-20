namespace QoL.FSMEdits;

public static class Abilities
{
    public static void All(PlayMakerFSM fsm)
    {
        Bind(fsm);
        FaydownNeedolinCheck(fsm);
        //Drifters(fsm);
    }

    public static void Bind(PlayMakerFSM fsm)
    {
        if (fsm is not { name: "Hero_Hornet(Clone)", FsmName: "Bind" })
            return;

        var callMethodProper = fsm.GetFirstActionOfType<CallMethodProper>("Sprint?");
        var boolTestMulti = fsm.GetFirstActionOfType<BoolTestMulti>("Sprint?");

        fsm.InsertMethod("Sprint?", () =>
        {
            if (Configs.BindDashRefresh.Value)
            {
                callMethodProper?.Enabled = false;
                boolTestMulti?.Enabled = false;
            } else
            {
                callMethodProper?.Enabled = true;
                boolTestMulti?.Enabled = true;
            }
        }, 0);
    }

    public static void FaydownNeedolinCheck(PlayMakerFSM fsm)
    {
        if (!Configs.RemoveFaydownNeedolinCheck.Value || fsm is not { FsmName: "DJ Get Sequence"})
            return;
        
        Plugin.Logger.LogDebug("Modifying Faydown Get Sequence FSM");

        fsm.ChangeTransition("Has Needolin?", "FALSE", "Dlg End");
    }

    public static void Drifters(PlayMakerFSM fsm)
    {
        if (fsm is not { name: "Hero_Hornet(Clone)", FsmName: "Umbrella Float" })
            return;

        var deflateState = fsm.GetState("Deflate")!;
        deflateState.GetFirstActionOfType<ListenForDashV2>()!.IsActive = true;
        deflateState.GetFirstActionOfType<CallMethodProper>()!.Enabled = false;

        var dashCancelState = fsm.GetState("Dash Cancel")!;
        dashCancelState.GetFirstActionOfType<CallMethodProper>()!.methodName = nameof(HeroController.GetAirdashed);
    }
}
