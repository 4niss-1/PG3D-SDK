namespace HuaweiMobileServices.Game;

internal class GamesClientWrapper : JavaObjectWrapper, IGamesClient
{

	public ITask<string> AppId
	{
		 get { } //Length: 103
	}

	public GamesClientWrapper(AndroidJavaObject javaObject) { }

	public ITask<bool> CancelGameService() { }

	public ITask<string> get_AppId() { }

	public ITask<Void> SetPopupsPosition(int paramInt) { }

}
