namespace UnityGameStarter.TwoDExtension.EditorUtilities.SpriteSlicing
{
    public sealed class SpriteSliceBatchSettings
    {
        internal SpriteBatchRule rule;
        internal bool ignoreEmptyCells = true;

        public SpriteBatchRule Rule => rule;
        public bool IgnoreEmptyCells => ignoreEmptyCells;
    }
}