using UnityEditor.PackageManager;

namespace UnityGameStarter.EditorUtilities.PackageManagement
{
    public static class PackageManagementLibrary
    {
        public static bool IsEmbeddedPackage(string path, bool ignoreIfDevelopmentProject = true)
        {
            if (string.IsNullOrEmpty(path)) return false;

            path = path.Replace('\\', '/');

            var package = PackageInfo.FindForAssetPath(path);

            if (package == null)  return false;

            if (ignoreIfDevelopmentProject && DevelopmentMarker.IsDevelopmentProject(
                typeof(PackageManagementLibrary), path, out _))
                return true;

            return package.source == PackageSource.Embedded;
        }
    }
}