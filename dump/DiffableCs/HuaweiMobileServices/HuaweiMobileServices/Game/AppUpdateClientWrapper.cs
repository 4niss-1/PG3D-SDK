namespace HuaweiMobileServices.Game;

public class AppUpdateClientWrapper : JavaObjectWrapper, IAppUpdateClient
{

	public AppUpdateClientWrapper(AndroidJavaObject javaObject) { }

	public void CheckAppUpdate(ICheckUpdateCallback checkUpdateCallback) { }

	public void ReleaseCallback() { }

	public void ShowUpdateDialog(AndroidJavaObject apkUpgradeInfo, bool mustBtnOne) { }

}
