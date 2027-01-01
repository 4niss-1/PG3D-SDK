namespace HuaweiMobileServices.Game;

public interface IEventsClient
{

	public ITask<IList<Event>> GetEventList(bool paramBoolean) { }

	public ITask<IList<Event>> GetEventListByIds(bool paramBoolean, string[] paramVarArgs) { }

	public void Grow(string aString, int aInt) { }

}
