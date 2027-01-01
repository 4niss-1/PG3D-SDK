namespace HuaweiMobileServices.Ads;

public class SplashAdLoadListener : JavaObjectWrapper
{
	private class SplashAdLoadListenerInterfaceWrapper : AndroidJavaProxy
	{
		private readonly Action m_OnAdDismissed; //Field offset: 0x20
		private readonly Action<int> m_OnAdFailedToLoad; //Field offset: 0x28
		private readonly Action m_OnAdLoaded; //Field offset: 0x30

		public SplashAdLoadListenerInterfaceWrapper(Action onAdDismissed, Action<int> onAdFailedToLoad, Action onAdLoaded) { }

		public void onAdDismissed() { }

		public void onAdFailedToLoad(int errorCode) { }

		public void onAdLoaded() { }

	}


	public SplashAdLoadListener(Action onAdDismissed, Action<int> onAdFailedToLoad, Action onAdLoaded) { }

}
