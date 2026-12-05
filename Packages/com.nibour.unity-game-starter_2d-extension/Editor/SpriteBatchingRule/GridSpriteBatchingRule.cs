using UnityEngine;
//using UnityGameStarter.CommonData;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    //[CreateAssetMenu(fileName = "GridSpriteBatchingRyle", 
        //menuName = SOMenuPathData.editor + "/Sprite Batching Rule/Grid")]
    public class GridSpriteBatchingRule : SpriteBatchingRule
    {
        public override string GetSpriteName(Texture2D texture, Vector2Int index, out string category)
        {
            category = texture.name;
            return $"{category}_{index.y}"; 
        }
    }
}