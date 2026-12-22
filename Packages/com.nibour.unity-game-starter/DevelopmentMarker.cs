using System.IO;
using UnityEngine;

namespace UnityGameStarter
{
    public static class DevelopmentMarker
    {
        private const string _developmentMarker = ".unity-game-starter-dev";

        public static bool IsDevelopmentProject(System.Type classType, string packageName, out string projectPath)
        {
            projectPath = Directory.GetParent(Application.dataPath).FullName;

            if (!File.Exists(Path.Combine(projectPath, _developmentMarker))) return false;

            var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(classType.Assembly);

            return info != null && info.name == packageName;
        }
    }
}
