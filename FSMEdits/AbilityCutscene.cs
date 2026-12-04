namespace QoL.FSMEdits;

public static class AbilityCutscene
{
    public static void All(PlayMakerFSM fsm)
    {
        if (!Configs.SkipAbilityCutscene.Value)
            return;

        Pinstress(fsm);
        Doctor(fsm);
        Seamstress(fsm);
        Plinney(fsm);
    }

    public static void Pinstress(PlayMakerFSM fsm)
    {
        if (fsm is not { name: "Pinstress Interior Ground Sit", FsmName: "Behaviour" })
            return;

        fsm.ChangeTransition("Reposition", FsmEvent.Finished.Name, "Msg");
        fsm.GetState("Fade Up")?.GetFirstActionOfType<Wait>()?.time = 1f;
    }
    
    public static void Doctor(PlayMakerFSM fsm)
    {
        if (fsm is not { name: "Doctor Fly", FsmName: "Dialogue" })
            return;

        var state = fsm.GetState("Set After Scene Pos's")!;
        
        state.AddMethod(() => HudCanvas.instance.targetFsm.SendEvent("OUT INSTANT"));
        fsm.ChangeTransition(state.Name, FsmEvent.Finished.Name, "Combo Bar Prompt");
    }
    
    public static void Seamstress(PlayMakerFSM fsm)
    {
        if (fsm is not { name: "Seamstress", FsmName: "Dialogue" })
            return;

        var cinematicState = fsm.GetState("Cinematic")!;
        cinematicState.DisableActionsOfType<StartCinematic>();

        fsm.AddTransition(cinematicState.Name, FsmEvent.Finished.Name, "Citadel Dlg Skip?");
    }

    public static void Plinney(PlayMakerFSM fsm)
    {
        if (fsm is not { name: "Plinney Inside", FsmName: "Dialogue" })
            return;

        fsm.InsertAction("Fade Down", new Wait()
        {
            time = 0f,
            finishEvent = FsmEvent.Finished
        }, 2);

        fsm.ChangeTransition("Fade Down", FsmEvent.Finished.Name, "Upgrade");
    }
}
