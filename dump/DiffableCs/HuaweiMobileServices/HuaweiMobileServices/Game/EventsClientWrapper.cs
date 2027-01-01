namespace HuaweiMobileServices.Game;

internal class EventsClientWrapper : JavaObjectWrapper, IEventsClient
{

	public EventsClientWrapper(AndroidJavaObject javaObject) { }

	public ITask<IList<Event>> GetEventList(bool paramBoolean) { }

	public ITask<IList<Event>> GetEventListByIds(bool paramBoolean, string[] paramVarArgs) { }

	public void Grow(string aString, int aInt) { }

}
