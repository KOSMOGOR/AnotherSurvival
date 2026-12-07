using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using Zenject;

public class GameStateMachine : IGameStateMachine, IInitializable, ITickable
{
    readonly Dictionary<Type, IGameState> _states;

    public IGameState Current { get; private set; }

    bool changingState = false;

    public GameStateMachine(
        // BootState boot,
        MainMenuState mainMenu,
        // LoadingState loading,
        GameplayState gameplay)
    {
        _states = new()
        {
            // [typeof(BootState)] = boot,
            [typeof(MainMenuState)] = mainMenu,
            // [typeof(LoadingState)] = loading,
            [typeof(GameplayState)] = gameplay,
        };
    }

    public void Initialize()
    {
#if UNITY_EDITOR
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == GetState<GameplayState>().SceneName)
            Enter<GameplayState>().Forget();
#else
        Enter<MainMenuState>().Forget();
#endif
    }

    public void Tick()
    {
        Current?.OnUpdate();
    }

    TState GetState<TState>() where TState : class, IGameState => _states[typeof(TState)] as TState;

    public async UniTaskVoid Enter<TState>() where TState : class, IGameState
    {
        if (changingState) return;
        changingState = true;
        await EnterInternal<TState>();
        changingState = false;
    }

    async UniTask EnterInternal<TState>() where TState : class, IGameState
    {
        Current?.OnExit();
        Current = GetState<TState>();
        if (SceneManager.GetActiveScene().name != Current.SceneName) await Current.EnterAsync();
        Current.OnEnter();
    }
}