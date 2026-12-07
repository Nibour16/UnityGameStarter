using System;
using System.Collections.Generic;
using UnityEngine;
using UnityGameStarter.CommonData;

namespace UnityGameStarter.StarterSettings
{
    [CreateAssetMenu(fileName = "StarterSettingsRoot", 
        menuName = SOMenuPathData.advanced + "/Starter Settings Root")]
    public sealed class StarterSettingsRoot : ScriptableObject
    {
        [SerializeField] private List<ScriptableObject> settings = new();

        public const string key = "UnityGameStarter.SettingsRoot";
        public IReadOnlyList<ScriptableObject> Settings => settings;
    }
}