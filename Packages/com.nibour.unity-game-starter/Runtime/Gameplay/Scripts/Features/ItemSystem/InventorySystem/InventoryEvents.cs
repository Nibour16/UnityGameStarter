namespace UnityGameStarter.Gameplay.Item 
{
    public abstract class ItemCollectionEvent
    {
        public readonly BaseItem item;
        public readonly int currentStack;

        public ItemCollectionEvent(BaseItem item, int currentStack)
        {
            this.item = item;
            this.currentStack = currentStack;
        }
    }

    public class ItemCollectedEvent : ItemCollectionEvent
    {
        public readonly string log;

        public ItemCollectedEvent(BaseItem item, int currentStack, string log = "") : base(item, currentStack) 
        {
            this.log = log;
        }
    }

    public class ItemRemovedEvent : ItemCollectionEvent
    {
        public ItemRemovedEvent(BaseItem item, int currentStack) : base(item, currentStack) { }
    }
}