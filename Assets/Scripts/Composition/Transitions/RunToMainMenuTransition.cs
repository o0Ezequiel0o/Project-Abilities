using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Scenes;
using Zeke.Scenes.Transitions;

public class RunToMainMenuTransition : MonoBehaviour
{
    [SerializeField] private RunLevelHandler runLevelHandler;
    [Space]
    [SerializeField] private SceneReference mainMenu;

    private GameTransitionHandler gameTransitions;

    [Inject]
    public void Construct(GameTransitionHandler gameTransitions)
    {
        this.gameTransitions = gameTransitions;
    }

    public void ExecuteTransition()
    {
        TransitionHandler handler = gameTransitions.Handler;

        List<ISceneTransition> transitions = new List<ISceneTransition>
        {
            new LoadScene(handler, mainMenu.Name, gameTransitions.BuildChildScope)
        };

        if (runLevelHandler != null && runLevelHandler.CurrentLevelInstance != null)
        {
            transitions.Add(new UnloadScene(handler, runLevelHandler.CurrentLevelInstance.Scene, null));
        }

        transitions.Add(new UnloadScene(handler, gameObject.scene, null));

        handler.ExecuteTransition(transitions);
    }
}