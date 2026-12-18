using UnityEngine;
using UnityGameStarter.CommonData;
using UnityGameStarter.UI;

namespace UnityGameStarter.StarterSettings.Quality
{
    [CreateAssetMenu(fileName = "NewLoadingUISettings", menuName = SOMenuPathData.quality + "/Loading UI Setting")]
    public sealed class LoadingUISettings : ScriptableObject, IStarterSetting
    {
        [SerializeField] private UIRoot loadingUIRoot;
        [SerializeField] private bool forceDontDestroyOnLoad = true;
        [SerializeField] private string loadingUIName = "LoadingUI";

        public UIRoot LoadingUIRoot => loadingUIRoot;
        public bool ForceDontDestroyOnLoad => forceDontDestroyOnLoad;
        public string LoadingUIName => loadingUIName;
    }
}

