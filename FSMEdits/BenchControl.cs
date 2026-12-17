namespace QoL.FSMEdits;

public static class BenchControl
{
    public static void BenchStorage(PlayMakerFSM fsm)
    {
        if (fsm.FsmName != "Bench Control")
            return;

        if (!Configs.BenchStorage.Value)
            return;

        fsm.ChangeTransition("At Bench", FsmEvent.Finished.Name, "Start Rest");
        fsm.ChangeTransition("At Bench", "FAKE", "Start Rest");

        fsm.ChangeTransition("Lifeblood State?", FsmEvent.Finished.Name, "Set Spawn Location");
        
        fsm.ChangeTransition("Current Map Zone", FsmEvent.Finished.Name, "Rest Burst");
        fsm.ChangeTransition("Override Map Zone", FsmEvent.Finished.Name, "Rest Burst");
    }
}