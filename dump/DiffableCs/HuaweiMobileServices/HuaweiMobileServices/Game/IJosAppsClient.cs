namespace HuaweiMobileServices.Game;

public interface IJosAppsClient
{

	public ITask<string> AppId
	{
		 get { } //Length: 0
	}

	public ITask<string> get_AppId() { }

	public ITask<Void> Init(AppParams appParams) { }

}
