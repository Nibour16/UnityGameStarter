namespace UnityGameStarter.Gameplay.Item 
{
    public abstract class ItemCollectionEvent
    {
        public readonly BaseItem item;
        public readonly int stack;

        public ItemCollectionEvent(BaseItem item, int stack)
        {
            this.item = item;
            this.stack = stack;
        }
    }

    public class ItemCollectedEvent : ItemCollectionEvent
    {
        public readonly string log;

        public ItemCollectedEvent(BaseItem item, int stack, string log = "") : base(item, stack) 
        {
            this.log = log;
        }
    }

    public class ItemRemovedEvent : ItemCollectionEvent
    {
        public ItemRemovedEvent(BaseItem item, int stack) : base(item, stack) { }
    }
}