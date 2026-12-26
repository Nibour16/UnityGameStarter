using System;
using UnityEngine;
using UnityGameStarter.FiniteStateMachine;
using UnityGameStarter.FiniteStateMachine.EventState;

namespace UnityGameStarter.Gameplay
{
    public enum ExitGameReason
    {
        Exit,
        Restart,
        OpenNewLevel
    }

    public class EnterGameExitEvent : EnterStateEvent<ExitGameState>
    {
        public ExitGameReason Reason { get; }
        public string TargetScene { get; }

        public EnterGameExitEvent(ExitGameReason reason, string targetScene = default)
        {
            Reason = reason;
            TargetScene = targetScene;
        }
    }

    public class GameStateMachine : StateMachine
    {
        protected override bool SetDefault => false;

        #region Game Exit
        [Header("Advanced")]
        [SerializeField] private bool alwaysUseDefaultExit = false;
        public bool AlwaysUseDefaultExit => alwaysUseDefaultExit;

        internal ExitGameReason reason = ExitGameReason.Exit;
        internal string nextTargetScene = default;
        #endregion

        protected override Type[] InitialStates => new[]
        {
            typeof(InitialGameState),
            typeof(LoadingState),
            typeof(GameplayState),
            typeof(PauseState),
            typeof(ExitGameState)
        };
    }
}