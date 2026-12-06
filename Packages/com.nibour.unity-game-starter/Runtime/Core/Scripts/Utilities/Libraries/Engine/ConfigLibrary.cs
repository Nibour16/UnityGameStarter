namespace UnityGameStarter.Config 
{
    public static class ConfigLibrary
    {
        public const string BootstrapConfigFolder = "BootstrapConfigs";
        public const string BootstrapRootFolder = "Assets/GameStarterTemplates/Resources";

        public static string GetBootstrapAssetPath(
            string configName, string customFolderPath = "", bool overrideRoot = false)
        {
            string defaultFolder = $"{BootstrapRootFolder}/{BootstrapConfigFolder}";
            return GetBootstrapPath(defaultFolder, customFolderPath, $"{configName}.asset", overrideRoot);
        }

        public static string GetBootstrapResourcePath(
            string configName, string customFolderPath = "", bool overrideRoot = false)
        {
            return GetBootstrapPath(BootstrapConfigFolder, customFolderPath, configName, overrideRoot);
        }

        private static string GetBootstrapPath(
            string rootFolder, string customFolderPath, string fileName, bool overrideRoot = false)
        {
            string folder = overrideRoot? customFolderPath : string.IsNullOrEmpty(customFolderPath)
                ? rootFolder : $"{rootFolder}/{customFolderPath}";

            return $"{folder}/{fileName}";
        }
    }
}