using UnityEngine;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    [System.Serializable]
    public sealed class SpriteSliceBatchSettings
    {
        internal Vector2Int cellSize = new(32, 32);
        internal Vector2Int offset = Vector2Int.zero;
        internal Vector2Int padding = Vector2Int.zero;

        internal bool ignoreEmptyCells = true;
    }
}
