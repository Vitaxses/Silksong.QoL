namespace QoL.FSMEdits;

public static class ToolPatch
{
    public static void ToolAttacks(PlayMakerFSM fsm)
    {
        if (fsm.FsmName != "Tool Attacks")
            return;

        Scuttlebrace(fsm);
        SnareSetter(fsm);
    }
    
    public static void Scuttlebrace(PlayMakerFSM fsm)
    {
        if (!Configs.OldScuttlebrace.Value)
            return;

        Plugin.Logger.LogDebug("Modifying Scuttlebrace Tool");
        
        var scuttleEnd = fsm.GetState("Scuttle End")!;
        
        scuttleEnd.GetFirstActionOfType<ListenForJump>()!.activeBool = true;
        scuttleEnd.GetFirstActionOfType<CheckIsCharacterGrounded>()!.Enabled = false;
    }
    
    public static void SnareSetter(PlayMakerFSM fsm)
    {
        if (!Configs.OldDelversDrillSnareSetter.Value)
            return;

        Plugin.Logger.LogDebug("Modifying Snare Setter Tool");
        fsm.GetFirstActionOfType<ClampVelocity2D>("Snare Down")!.Enabled = false;
    }
}
