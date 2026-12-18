namespace UnityGameStarter.Gameplay.Item 
{
    public abstract class ItemCollectionEvent
    {
        public readonly ItemData item;
        public readonly int stack;

        public ItemCollectionEvent(ItemData item, int stack)
        {
            this.item = item;
            this.stack = stack;
        }
    }

    public class ItemCollectedEvent : ItemCollectionEvent
    {
        public readonly string log;

        public ItemCollectedEvent(ItemData item, int stack, string log = "") : base(item, stack) 
        {
            this.log = log;
        }
    }

    public class ItemRemovedEvent : ItemCollectionEvent
    {
        public ItemRemovedEvent(ItemData item, int stack) : base(item, stack) { }
    }
}