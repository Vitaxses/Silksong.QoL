namespace QoL.FSMEdits;

public static class BossManipulation
{
    public static void Lace2AIUpslashBreak(PlayMakerFSM fsm)
    {
        if (!Configs.LaceAIManip.Value || fsm is not { FsmName: "Control", name: "Lace Boss2 New" })
            return;

        fsm.FindFloatVariable("Fall Check Speed")!.Value = -1f;
        
        OldLogic("Close", "Far", "Idle");

        void OldLogic(params string[] states)
        {
            foreach (var name in states)
            {
                var state = fsm.GetState(name);
                if (state == null)
                    continue;
                    
                state.GetFirstActionOfType<FloatCompare>()?.Enabled = true;
                state.GetFirstActionOfType<CheckIsCharacterGrounded>()?.Enabled = false;
            }
        }
        
        fsm.GetFirstActionOfType<SetVelocityAsAngle>("Downstab")!.everyFrame = false; // It was like this on rp?
    }
}