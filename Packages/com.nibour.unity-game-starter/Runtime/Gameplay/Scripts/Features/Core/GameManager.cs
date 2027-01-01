using UnityEngine;
using UnityEngine.SceneManagement;
using UnityGameStarter.CommonData;
using UnityGameStarter.Events;
using UnityGameStarter.FiniteStateMachine;
using UnityGameStarter.RuntimeCore;
using UnityGameStarter.SingletonPattern;

namespace UnityGameStarter.Gameplay
{
    /// <summary>
    /// Central gameplay manager that handles the gameplay states tracking and the gameplay loop
    /// </summary>
    [RequireComponent(typeof(GameStateMachine))]
    public class GameManager : Singleton<GameManager>
    {
        [SerializeField] private GameplayData data;
        private GameStateMachine _stateMachine;

        public GameplayData Data => data;
        public bool IsPaused => _stateMachine.CurrentState.GetType() == typeof(PauseState);

        public BaseState CurrentState => _stateMachine.CurrentState;

        protected override void Awake()
        {
            base.Awake();

            RuntimeManager.Instance.Refresh();

            _stateMachine = GetComponent<GameStateMachine>();
            _stateMachine.SetState<InitialGameState>();

            if (data != null)
                EventManager.Instance.Publish(new RuntimeScale(data.gameTimeScale));
        }

        protected override void OnApplicationQuit()
        {
            LeaveGame();
            base.OnApplicationQuit();
        }

        public void LoadGame() 
        {
            _stateMachine.SetState<LoadingState>();
        }

        public void PauseGame() 
        {
            _stateMachine.SetState<PauseState>();
        }

        public void EnterGame() 
        {
            _stateMachine.SetState<GameplayState>();
        }

        public void NextLevel(string levelName)
        {
            _stateMachine.reason = ExitGameReason.OpenNewLevel;
            _stateMachine.nextTargetScene = levelName;
            _stateMachine.SetState<ExitGameState>();
        }

        public void NextLevel(Scene newLevel) => NextLevel(newLevel.name);

        public void RestartGame() 
        {
            _stateMachine.reason = ExitGameReason.Restart;
            _stateMachine.SetState<ExitGameState>();
        }

        public void LeaveGame() 
        {
            _stateMachine.reason = ExitGameReason.Exit;
            _stateMachine.SetState<ExitGameState>();
        }
    }
}