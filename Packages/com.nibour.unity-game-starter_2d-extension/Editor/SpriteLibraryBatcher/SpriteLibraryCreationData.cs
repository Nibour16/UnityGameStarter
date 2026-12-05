using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace UnityGameStarter.TwoDExtension.EditorUtilities.SpriteLibraries
{
    public struct SpriteLibraryCreationData
    {
        public string directory;
        public string libraryName;
        public SpriteLibraryAsset mainLibrary;
        public Dictionary<string, Dictionary<string, Sprite>> categories;
    }
}
