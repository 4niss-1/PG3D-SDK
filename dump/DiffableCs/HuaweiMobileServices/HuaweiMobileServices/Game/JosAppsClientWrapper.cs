namespace HuaweiMobileServices.Game;

internal class JosAppsClientWrapper : JavaObjectWrapper, IJosAppsClient
{

	public ITask<string> AppId
	{
		 get { } //Length: 288
	}

	public JosAppsClientWrapper(AndroidJavaObject javaObject) { }

	public ITask<string> get_AppId() { }

	public ITask<Void> Init(AppParams appParams) { }

}
