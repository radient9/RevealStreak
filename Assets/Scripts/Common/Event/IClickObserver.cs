namespace Common.Event
{
    public interface IClickObserver
    {
        public void OnClick(IClickSubject subject);
    }
}