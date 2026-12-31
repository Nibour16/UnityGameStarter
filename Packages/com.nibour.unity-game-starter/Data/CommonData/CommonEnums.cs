namespace UnityGameStarter.CommonData 
{
    public enum InitializationState
    {
        Uninitialized,
        Initializing,
        Initialized
    }

    public enum ActivateState
    {
        Active,
        Disable,
        Destroy,
        Invalid
    }

    public enum TaskResult 
    {
        Inactive,
        Success,
        Fail,
        InProgress
    }
}