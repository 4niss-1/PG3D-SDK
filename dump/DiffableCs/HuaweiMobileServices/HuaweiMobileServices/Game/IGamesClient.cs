namespace HuaweiMobileServices.Game;

public interface IGamesClient
{

	public ITask<string> AppId
	{
		 get { } //Length: 0
	}

	public ITask<bool> CancelGameService() { }

	public ITask<string> get_AppId() { }

	public ITask<Void> SetPopupsPosition(int paramInt) { }

}
