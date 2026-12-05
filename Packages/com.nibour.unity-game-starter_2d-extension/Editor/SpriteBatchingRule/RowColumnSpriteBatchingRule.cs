using UnityEngine;
//using UnityGameStarter.CommonData;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    //[CreateAssetMenu(fileName = "RowColumnSpriteBatchingRyle", 
        //menuName = SOMenuPathData.editor + "/Sprite Batching Rule/Row Column")]
    public class RowColumnSpriteBatchingRule : SpriteBatchingRule
    {
        public override string GetSpriteName(Texture2D texture, Vector2Int index, out string category)
        {
            category = $"{texture.name}_{index.y}";
            return $"{category}_{index.x}";
        }
    }
}
