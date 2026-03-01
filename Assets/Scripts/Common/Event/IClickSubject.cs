namespace Common.Event
{
    public interface IClickSubject
    {
        public void AddClickObserver(IClickObserver observer);
        public void RemoveClickObserver(IClickObserver observer);
        public void NotifyClickObservers();
    }
}