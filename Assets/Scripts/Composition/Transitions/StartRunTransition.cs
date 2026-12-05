using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Scenes;
using Zeke.Scenes.Transitions;

public class StartRunTransition : MonoBehaviour
{
    [SerializeField] private SceneReference runScene;

    private GameTransitionHandler gameTransitionHandler;

    [Inject]
    public void Construct(GameTransitionHandler gameTransitionHandler)
    {
        this.gameTransitionHandler = gameTransitionHandler;
    }

    public void ExecuteTransition()
    {
        TransitionHandler handler = gameTransitionHandler.Handler;

        List<ISceneTransition> transitions = new List<ISceneTransition>
        {
            new LoadScene(handler, runScene.Name, gameTransitionHandler.BuildChildScope),
            new UnloadScene(handler, gameObject.scene)
        };

        handler.ExecuteTransition(transitions);
    }
}