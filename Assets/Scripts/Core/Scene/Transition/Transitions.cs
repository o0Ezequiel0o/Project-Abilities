using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zeke.Scenes.Transitions
{
    public interface ISceneTransition
    {
        public void Execute(Action<TransitionHandler.AsyncResult, State> onCompleted);

        public void Cancel();
    }

    public enum State
    {
        None,
        Executing,
        Completed,
        Canceled,
        Failed
    }

    [Serializable]
    public class Transition
    {
        public IReadOnlyCollection<ISceneTransition> Transitions => transitions;
        public State State => state;

        private readonly TransitionHandler handler;
        private readonly Queue<ISceneTransition> transitions;
        private readonly Stack<Scene> loadedScenes = new Stack<Scene>();

        private ISceneTransition currentTransition;
        [SerializeField] private State state = State.None;

        public Transition(TransitionHandler handler, Queue<ISceneTransition> transitions)
        {
            this.handler = handler;
            this.transitions = transitions;
            currentTransition = null;
        }

        public void Execute()
        {
            if (state == State.None)
            {
                state = State.Executing;
                ExecuteNext(default, state);
            }
        }

        public void Cancel()
        {
            if (state == State.None || state == State.Executing)
            {
                state = State.Canceled;

                currentTransition?.Cancel();

                while (transitions.Count > 0)
                {
                    transitions.Dequeue().Cancel();
                }

                RollbackLoadedScenes();
            }
        }

        private void ExecuteNext(TransitionHandler.AsyncResult previousResult, State previousState)
        {
            if (state != State.Executing)
            {
                Debug.LogWarning($"'{nameof(ExecuteNext)}' was called while transition state is '{state}'.");
                return;
            }

            if (previousResult.completed && previousResult.scene.IsValid())
            {
                if (currentTransition is LoadScene)
                {
                    loadedScenes.Push(previousResult.scene);
                }
            }

            if (transitions.Count > 0)
            {
                currentTransition = transitions.Dequeue();
                currentTransition.Execute(ExecuteNext);
            }
            else
            {
                state = State.Completed;

                currentTransition = null;
                loadedScenes.Clear();

                handler.FinishTransition(this);
            }
        }

        private void RollbackLoadedScenes()
        {
            if (loadedScenes.Count == 0) return;

            Scene scene = loadedScenes.Pop();

            if (scene.IsValid() && scene.isLoaded)
            {
                AsyncOperation op = SceneManager.UnloadSceneAsync(scene);

                if (op != null)
                {
                    op.completed += _ => RollbackLoadedScenes();
                    return;
                }
            }

            RollbackLoadedScenes();
        }
    }

    public class UnloadScene : ISceneTransition
    {
        private readonly TransitionHandler handler;
        private readonly Action<TransitionHandler.AsyncResult> onStepCompleted;
        private readonly Scene scene;

        private State state = State.None;

        public UnloadScene(TransitionHandler handler, Scene scene, Action<TransitionHandler.AsyncResult> onStepCompleted)
        {
            this.handler = handler;
            this.scene = scene;

            this.onStepCompleted = onStepCompleted;
        }

        public UnloadScene(TransitionHandler handler, Scene scene) : this(handler, scene, null) { }

        public void Execute(Action<TransitionHandler.AsyncResult, State> onNext)
        {
            if (state == State.None)
            {
                state = State.Executing;
                handler.UnloadAsync(scene, unloadedScene => OnCompleted(unloadedScene, onNext));
            }
        }

        public void Cancel()
        {
            if (state == State.None || state == State.Executing)
            {
                state = State.Canceled;
            }    
        }

        private void OnCompleted(TransitionHandler.AsyncResult result, Action<TransitionHandler.AsyncResult, State> onNext)
        {
            if (state == State.Executing)
            {
                state = result.completed == true ? State.Completed : State.Failed;

                onStepCompleted?.Invoke(result);
                onNext?.Invoke(result, state);
            }
        }
    }

    public class LoadScene : ISceneTransition
    {
        private readonly TransitionHandler handler;
        private readonly Action<TransitionHandler.AsyncResult> onStepCompleted;
        private readonly string name;

        private State state = State.None;

        public LoadScene(TransitionHandler handler, string name, Action<TransitionHandler.AsyncResult> onStepCompleted)
        {
            this.handler = handler;
            this.name = name;

            this.onStepCompleted = onStepCompleted;
        }

        public LoadScene(TransitionHandler handler, string name) : this(handler, name, null) { }

        public void Execute(Action<TransitionHandler.AsyncResult, State> onNext)
        {
            if (state == State.None)
            {
                state = State.Executing;
                handler.LoadAsync(name, unloadedScene => OnCompleted(unloadedScene, onNext));
            }
        }

        public void Cancel()
        {
            if (state == State.None || state == State.Executing)
            {
                state = State.Canceled;
            }
        }

        private void OnCompleted(TransitionHandler.AsyncResult result, Action<TransitionHandler.AsyncResult, State> onNext)
        {
            if (state == State.Canceled)
            {
                if (result.completed && result.scene.IsValid())
                {
                    handler.UnloadAsync(result.scene, null);
                }
                return;
            }

            if (state == State.Executing)
            {
                state = result.completed == true ? State.Completed : State.Failed;

                onStepCompleted?.Invoke(result);
                onNext?.Invoke(result, state);
            }
        }
    }
}