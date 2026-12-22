using UnityGameStarter.SaveAndLoad;
using UnityGameStarter.SingletonPattern;

[RuntimeSingleton]
public class GameSaveManager : SaveLoadManager<GameSaveManager, BinarySaveStrategy>
{
    private BinarySaveStrategy _strategy;

    protected override BinarySaveStrategy Strategy
    {
        get
        {
            if (_strategy == null)
                return _strategy = new();

            return _strategy;
        }
    }
}