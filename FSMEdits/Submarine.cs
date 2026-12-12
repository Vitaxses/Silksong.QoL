namespace QoL.FSMEdits;

public static class Submarine
{

    public static bool IsInSubmarineScene(Component component) =>
        FastTravelScenes._baySubScenes.ContainsValue(GameManager.InternalBaseSceneName(component.gameObject.scene.name));

    public static void Sub(PlayMakerFSM fsm)
    {
        if (fsm is { FsmName: "Sub Map", name: "Machine" })
        {
            if (Configs.SkipCutscene.Value)
            {
                fsm.GetFirstActionOfType<StartPreloadingScene>("Choose Scene")!.Enabled = false;
                fsm.GetFirstActionOfType<LoadSceneSingleCustom>("Load Next Scene")!.Enabled = false;
                
                if (Configs.SubmarineNoFlingAnim.Value != Configs.SubmarineSpawnAnim.Inside)
                    fsm.AddMethod("Load Next Scene", () =>
                    {
                        GameManager.instance.AwardAchievement("BAY_GET_SUB");
                        GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo()
                        {
                            EntryGateName = "door_fastTravelExit",
                            SceneName = GameManager.instance.playerData.nextScene,
                            PreventCameraFadeOut = true,
                            Visualization = GameManager.SceneLoadVisualizations.Custom,
                            AsyncPriority = -10,
                            AlwaysUnloadUnusedAssets = true
                        });
                    });
            }

            if (Configs.SubmarineNoFlingAnim.Value == Configs.SubmarineSpawnAnim.Inside)
            {
                fsm.AddMethod("Can Travel?", () => fsm.SendEvent(PlayerData.instance.BaySubmersibleLocation == GlobalEnums.BaySubTravelLocations.Armada ? "FALSE" : ""));

                var toScene = fsm.FindStringVariable("To Scene")!;
                fsm.AddMethod("Choose Scene", () => 
                {
                    toScene.Value = GameManager.instance.sceneName;
                });

                // Normally null
                fsm.FindGameObjectVariable("Respawn Marker")!.Value = UObject.FindObjectsByType<RespawnMarker>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .First(b => b.transform.parent != null && b.transform.parent.name.Equals("normal", StringComparison.OrdinalIgnoreCase)).gameObject;

                fsm.GetFirstActionOfType<SetDeathRespawnOtherScene>("Armada Saves")!.Enabled = false;

                fsm.GetFirstActionOfType<LoadSceneSingleCustom>("Load Next Scene")!.Enabled = false;
                fsm.AddMethod("Load Next Scene", () => 
                {
                    GameManager.instance.AwardAchievement("BAY_GET_SUB");
                    GameManager.instance.ReadyForRespawn(false); // Reload room
                });
            }
        }

        if (fsm is { gameObject.scene.name: "Bay_Armada", FsmName: "Control", name: "submersible outer" } && IsInSubmarineScene(fsm))
        {
            if (Configs.SubmarineNoFlingAnim.Value == Configs.SubmarineSpawnAnim.Inside)
            {
                GameManager.instance.SetDeathRespawnSimple("Death Respawn Marker Sub", 0, true);
            }
        }

        if (fsm is not { FsmName: "Sub Arrive", name: "door_fastTravelExit" } || !IsInSubmarineScene(fsm))
            return;

        Plugin.Logger.LogDebug("Modifying Submarine FSM");

        var sub = fsm.FindGameObjectVariable("Root")!.Value;

        if (Configs.FasterSubmarineAnimations.Value)
        {
            sub.GetComponent<Animator>().speed = 10f;
        }

        var spawnMode = Configs.SubmarineNoFlingAnim.Value;
        if (spawnMode == Configs.SubmarineSpawnAnim.Outside)
        {
            fsm.GetFirstActionOfType<CalculateProjectileVelocity>("Hero Fling Out")!.Enabled = false;
            fsm.ChangeTransition("Hero Fling Out", FsmEvent.Finished.Name, "End");

            fsm.DisableActionsOfType<AnimatorPlayStateWait>("Arrive");
            fsm.DisableActionsOfType<PlayAudioEvent>("Arrive");
            fsm.DisableActionsOfType<Wait>("Arrive");
            fsm.GetFirstActionOfType<ScreenFader>("Set Gone")!.Enabled = false;
            
            fsm.AddAction("Arrive", new ScreenFader()
            {
                startColour =  Color.black,
                endColour = Color.clear,
                duration = 1f
            });

            fsm.AddMethod("Set Gone", () => HeroController.instance.transform.SetPosition2D(fsm.transform.GetPositionX(), fsm.transform.GetPositionY()));
            fsm.AddMethod("End", HeroController.instance.StartAnimationControlToIdle);
        }
    }
}
