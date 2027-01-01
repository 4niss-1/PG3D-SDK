namespace HuaweiMobileServices.Ads.InstallReferrer;

public class InstallReferrerStateCallbackListener : JavaObjectWrapper
{
	private class InstallReferrerStateCallbackListenerInterfaceWrapper : AndroidJavaProxy, IInstallReferrerStateCallback
	{
		private readonly Action<int> m_OnInstallReferrerSetupFinished; //Field offset: 0x20
		private readonly Action m_OnInstallReferrerServiceDisconnected; //Field offset: 0x28

		public InstallReferrerStateCallbackListenerInterfaceWrapper(Action<int> onInstallReferrerSetupFinished, Action onInstallReferrerServiceDisconnected) { }

		public void onInstallReferrerServiceDisconnected() { }

		public void onInstallReferrerSetupFinished(int responseCode) { }

	}


	public InstallReferrerStateCallbackListener(Action<int> onInstallReferrerSetupFinished, Action onInstallReferrerServiceDisconnected) { }

}
