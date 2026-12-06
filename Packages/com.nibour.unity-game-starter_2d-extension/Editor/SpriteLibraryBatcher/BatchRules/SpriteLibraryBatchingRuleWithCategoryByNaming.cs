using System.Collections.Generic;
using UnityEngine;
using UnityGameStarter.EditorUtilities;
//using UnityGameStarter.CommonData;

namespace UnityGameStarter.TwoDExtension.EditorUtilities.SpriteLibraries
{
    //[CreateAssetMenu(fileName = "SpriteLibraryWithCategoriesByNaming", 
        //menuName = SOMenuPathData.editor + "/Sprite Library Batch Rule/Sprite Library With Categories By Naming")]
    public class SpriteLibraryBatchingRuleWithCategoryByNaming : SpriteLibraryBatchRule
    {
        private SpriteBatchRule _batchingRule;

        protected internal override void DrawSettings()
        {
            if (!_batchingRule)
            {
                _batchingRule = SpriteBatchRuleOffer.Rule;

                if (!_batchingRule) return;
            }

            _batchingRule = (SpriteBatchRule)EditorWindowLibrary.DrawField(
                "Sprite Batching Rule", _batchingRule, typeof(SpriteBatchRule));
        }

        protected override Dictionary<string, Dictionary<string, Sprite>> GetCategories(
            Texture2D texture, HashSet<Sprite> sprites)
        {
            if (!_batchingRule) 
            {
                _batchingRule = SpriteBatchRuleOffer.Rule;

                if (!_batchingRule) return null;
            }

            Dictionary<string, Dictionary<string, Sprite>> categories = new();

            foreach (Sprite sprite in sprites)
            {
                if (sprite == null) continue;

                string label = _batchingRule.GetSpriteID(
                    texture, _batchingRule.GetSpriteIndex(texture, sprite), out string category);

                if (string.IsNullOrEmpty(category)) continue;

                if (!categories.TryGetValue(category, out Dictionary<string, Sprite> labels))
                    categories.Add(category, labels = new Dictionary<string, Sprite>());

                labels[label] = sprite;
            }

            return categories;
        }
    }
}
