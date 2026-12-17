namespace QoL.FSMEdits;

public static class FasterNPC
{
    public static void All(PlayMakerFSM fsm)
    {
        CogworkDancers(fsm);
        LaceCitadel(fsm);
        CogworkPuzzle(fsm);
        OceanControl(fsm);
        
        if (fsm.FsmName != "Dialogue")
            return;

        Seamstress(fsm);
        Caretaker(fsm);
        Shakra(fsm);
        Vaultkeeper(fsm);
        LastConductor(fsm);
        Mergwin(fsm);
    }

    public static void OceanControl(PlayMakerFSM fsm)
    {
        if (!Configs.SkipCaptainOceanRise.Value || fsm is not { gameObject.scene.name: "Bay_Treasure_Island", name: "Start Range", FsmName: "Control" })
            return;

        fsm.DisableActionsOfType<StartRoarEmitterV2>("Rumble Start");
    }

    public static void Mergwin(PlayMakerFSM fsm)
    {
        if (fsm.name != "Gourmand Servant" || !Configs.FasterLoyalMergwin.Value)
            return;

        var state = fsm.GetState("Complete?")!;
        var setIdleAnim = fsm.AddState("Set Idle Anim");
        var gourmand = fsm.FindGameObjectVariable("Gourmand")?.Value;
        setIdleAnim.AddMethod(() =>
        {
            fsm.GetComponent<tk2dLookAnimNPC>().Activate();
            gourmand!.SetActive(false);
        });

        setIdleAnim.AddTransition(FsmEvent.Finished.Name, "Idle");

        state.ChangeTransition("TRACKED", setIdleAnim.Name);
        state.ChangeTransition("FALSE", setIdleAnim.Name);
        
        fsm.GetFirstActionOfType<BoolTestMulti>("Idle")?.Enabled = false; // Hero away check
    }

    public static void CogworkDancers(PlayMakerFSM fsm)
    {
        var statueType = Configs.FasterCogworkStatues.Value;
        if (statueType != Configs.FastCogworkStatues.None && fsm is { FsmName: "Sequence", name: "Boss Scene", gameObject.scene.name: "Cog_Dancers"})
        {
            Plugin.Logger.LogDebug("Modifying Cogwork Core statues");
            
            if (!PlayerData.instance.defeatedCogworkDancers && statueType != Configs.FastCogworkStatues.LiftUnlocked)
                fsm.ChangeTransition("Repeat?", "CANCEL", "All Talk Choose Dlg");
            
            if (statueType != Configs.FastCogworkStatues.QuestUnlocked)
                fsm.ChangeTransition("Statues End Singing", FsmEvent.Finished.Name, "Return Control");
        }
    }

    public static void LaceCitadel(PlayMakerFSM fsm)
    {
        if (!Configs.FasterLaceAct2.Value || fsm is not { FsmName: "Control", name: "Lace NPC Citadel Meet" })
            return;

        Plugin.Logger.LogDebug("Modifying Citadel Lace dialogue");

        bool lastSceneWasBellway = fsm.gameObject.scene.name == "Song_20";
        fsm.DisableActionsOfType<SetMeshRenderer>("Init");
        fsm.AddMethod("Init", (action) =>
        {
            fsm.transform.position += lastSceneWasBellway ? new(5.86f, 0f, 0f) : new(-6f, 0f, 0f); // Lace pos
            if (lastSceneWasBellway)
                fsm.transform.GetChild(0).localPosition += new Vector3(-2f, 0f); // Cutscene trigger
        });

        fsm.DisableActionsOfType<HeroPlayLookUpAnim>("Look Up");
        fsm.DisableActionsOfType<Wait>("Look Up");
        fsm.ChangeTransition("Look Up", FsmEvent.Finished.Name, "Wait");
        fsm.DisableActionsOfType<Wait>("Wait");
        fsm.ChangeTransition("Wait", FsmEvent.Finished.Name, "Jump Antic");
        fsm.AddAction("Jump Antic", new Wait()
        {
            time = 0.1f,
            finishEvent = FsmEvent.Finished
        });

        fsm.DisableActionsOfType<Wait>("Wait");

        fsm.DisableActionsOfType<Wait>("Quest Update");
        fsm.GetFirstActionOfType<Wait>("Wake Rumble")!.time = 0.5f;
    }

    public static void CogworkPuzzle(PlayMakerFSM fsm)
    {
        if (!Configs.FasterMelodyObtain.Value || fsm is not { FsmName: "Cyllinder States", name: "puzzle cyllinders" })
            return;

        Plugin.Logger.LogDebug("Modifying Cogwork Core puzzle");

        fsm.DisableActionsOfType<Wait>("Singing 2");
        fsm.GetFirstActionOfType<Wait>("BG Choir On")!.enabled = false;
        fsm.GetLastActionOfType<Wait>("BG Choir On")!.time = 2f;
    }

    public static void Seamstress(PlayMakerFSM fsm)
    {
        if (!Configs.FasterSeamstress.Value || fsm.gameObject is not { name: "Seamstress", scene.name: "Bone_East_Umbrella" })
            return;

        Plugin.Logger.LogDebug("Modifying Seamstress Dialogue");

        fsm.GetState("DLG After Dress")!.DisableAction(0);
        fsm.gameObject.transform.Find("Exit Lore Wall").localPosition = new Vector3(-30f, 1.91f, 0f);
    }

    public static void Caretaker(PlayMakerFSM fsm)
    {
        if (!Configs.FasterCaretaker.Value || fsm.gameObject is not { name: "Enclave Caretaker FirstMeet", scene.name: "Song_Enclave" })
            return;

        Plugin.Logger.LogDebug("Modifying Caretaker Dialogue");

        if (PlayerData.instance.bellShrineEnclave)
            PlayerData.instance.metCaretaker = true;
    }

    public static void Shakra(PlayMakerFSM fsm)
    {
        if (!Configs.FasterShakra.Value || fsm.gameObject.name != "Mapper NPC")
            return;

        Plugin.Logger.LogDebug("Modifying Shakra Dialogue");
        PlayerData.instance.metMapper = true;
    }
    
    public static void Vaultkeeper(PlayMakerFSM fsm)
    {
        if (fsm.gameObject.name != "Librarian")
            return;

        if (fsm.GetState("Needolin Pre Wait") == null)
            return;

        var board = fsm.GetComponent<RelicBoardOwner>();
        if (Configs.FasterVaultkeeper.Value && (board.IsAnyRelicsToDeposit() || board.list.SelectMany(type => type.Relics).Any(relic => relic.SavedData.IsDeposited)))
        {
            Plugin.Logger.LogDebug("Modifying Vaultkeeper dialogue");
            
            fsm.ChangeTransition("Init", FsmEvent.Finished.Name, "Roar End Small");
            fsm.DisableActionsOfType<CheckTrackTriggerCount>("Idle");
        }

        if (Configs.FasterMelodyObtain.Value)
        {
            Plugin.Logger.LogDebug("Modifying Vaultkeeper melody sequence");
            
            fsm.DisableActionsOfType<Wait>("Needolin Pre Wait");
            fsm.ChangeTransition("Needolin Pre Wait", FsmEvent.Finished.Name, "Needolin");
        }
    }

    public static void LastConductor(PlayMakerFSM fsm)
    {
        if (!Configs.FasterMelodyObtain.Value || fsm.gameObject.name != "Last Conductor NPC")
            return;

        Plugin.Logger.LogDebug("Modifying Last Conductor NPC dialogue");

        var startNeedolinState = fsm.GetState("Run Melody Play Prompted")!;
        
        var runFsm = startNeedolinState.GetFirstActionOfType<RunFSM>()!.fsmTemplateControl.RunFsm;
        var skipPrompt = runFsm.AddBoolVariable("Skip Prompt");

        runFsm.AddTransition("Init", "SKIP", "Needolin Start");

        runFsm.AddAction("Init", new BoolTest()
        {
            boolVariable = skipPrompt,
            isTrue = FsmEvent.GetFsmEvent("SKIP")
        });
        
        startNeedolinState.GetLastActionOfType<Wait>()!.time = 4f;
        startNeedolinState.ChangeTransition(FsmEvent.Finished.Name, "Set Learned Melody 2");
        
        fsm.InsertMethod("Playing Wait", 1, _ =>
        {
            EventRegister.SendEvent("NEEDOLIN LOCK");
            skipPrompt.Value = true;
            fsm.SendEvent("MELODY");
        });

        fsm.InsertMethod("Idle", 0, () =>
        {
            skipPrompt.Value = false;
        });

        fsm.AddTransition("Playing Wait", "MELODY", startNeedolinState.Name);
        fsm.InsertMethod("End Dialogue", 1, _ =>
        {
            EventRegister.SendEvent("FSM CANCEL");
            
            HeroController.instance.RegainControl();

            if (!HudCanvas.IsVisible) 
            {
                // Why TC
                HudCanvas canvas = HudCanvas.instance;
                canvas.targetFsm.SendEvent("IN");
                FSMUtility.SendEventToGameObject(canvas.gameObject, "INVENTORY OPEN COMPLETE", true);
            }
        });
    }
}
