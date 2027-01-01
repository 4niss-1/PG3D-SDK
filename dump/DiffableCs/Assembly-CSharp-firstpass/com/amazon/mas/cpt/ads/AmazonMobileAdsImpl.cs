namespace com.amazon.mas.cpt.ads;

public abstract class AmazonMobileAdsImpl : IAmazonMobileAds
{
	private abstract class AmazonMobileAdsBase : AmazonMobileAdsImpl
	{
		private static readonly object startLock; //Field offset: 0x0
		private static bool startCalled; //Field offset: 0x8

		private static AmazonMobileAdsBase() { }

		public AmazonMobileAdsBase() { }

		public override void AddAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

		public override void AddAdDismissedListener(AdDismissedDelegate responseDelegate) { }

		public override void AddAdExpandedListener(AdExpandedDelegate responseDelegate) { }

		public override void AddAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

		public override void AddAdLoadedListener(AdLoadedDelegate responseDelegate) { }

		public override void AddAdResizedListener(AdResizedDelegate responseDelegate) { }

		public override IsEqual AreAdsEqual(AdPair adPair) { }

		private string AreAdsEqualJson(string jsonMessage) { }

		public override void CloseFloatingBannerAd(Ad ad) { }

		private string CloseFloatingBannerAdJson(string jsonMessage) { }

		public override Ad CreateFloatingBannerAd(Placement placement) { }

		private string CreateFloatingBannerAdJson(string jsonMessage) { }

		public override Ad CreateInterstitialAd() { }

		private string CreateInterstitialAdJson(string jsonMessage) { }

		public override void EnableGeoLocation(ShouldEnable shouldEnable) { }

		private string EnableGeoLocationJson(string jsonMessage) { }

		public override void EnableLogging(ShouldEnable shouldEnable) { }

		private string EnableLoggingJson(string jsonMessage) { }

		public override void EnableTesting(ShouldEnable shouldEnable) { }

		private string EnableTestingJson(string jsonMessage) { }

		protected abstract void Init() { }

		public override IsReady IsInterstitialAdReady() { }

		private string IsInterstitialAdReadyJson(string jsonMessage) { }

		public override LoadingStarted LoadAndShowFloatingBannerAd(Ad ad) { }

		private string LoadAndShowFloatingBannerAdJson(string jsonMessage) { }

		public override LoadingStarted LoadInterstitialAd() { }

		private string LoadInterstitialAdJson(string jsonMessage) { }

		protected abstract string NativeAreAdsEqualJson(string jsonMessage) { }

		protected abstract string NativeCloseFloatingBannerAdJson(string jsonMessage) { }

		protected abstract string NativeCreateFloatingBannerAdJson(string jsonMessage) { }

		protected abstract string NativeCreateInterstitialAdJson(string jsonMessage) { }

		protected abstract string NativeEnableGeoLocationJson(string jsonMessage) { }

		protected abstract string NativeEnableLoggingJson(string jsonMessage) { }

		protected abstract string NativeEnableTestingJson(string jsonMessage) { }

		protected abstract string NativeIsInterstitialAdReadyJson(string jsonMessage) { }

		protected abstract string NativeLoadAndShowFloatingBannerAdJson(string jsonMessage) { }

		protected abstract string NativeLoadInterstitialAdJson(string jsonMessage) { }

		protected abstract string NativeRegisterApplicationJson(string jsonMessage) { }

		protected abstract string NativeSetApplicationKeyJson(string jsonMessage) { }

		protected abstract string NativeShowInterstitialAdJson(string jsonMessage) { }

		public override void RegisterApplication() { }

		private string RegisterApplicationJson(string jsonMessage) { }

		protected abstract void RegisterCallback() { }

		protected abstract void RegisterCrossPlatformTool() { }

		protected abstract void RegisterEventListener() { }

		public override void RemoveAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

		public override void RemoveAdDismissedListener(AdDismissedDelegate responseDelegate) { }

		public override void RemoveAdExpandedListener(AdExpandedDelegate responseDelegate) { }

		public override void RemoveAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

		public override void RemoveAdLoadedListener(AdLoadedDelegate responseDelegate) { }

		public override void RemoveAdResizedListener(AdResizedDelegate responseDelegate) { }

		public override void SetApplicationKey(ApplicationKey applicationKey) { }

		private string SetApplicationKeyJson(string jsonMessage) { }

		public override AdShown ShowInterstitialAd() { }

		private string ShowInterstitialAdJson(string jsonMessage) { }

		protected void Start() { }

		public override void UnityFireEvent(string jsonMessage) { }

	}

	private class AmazonMobileAdsDefault : AmazonMobileAdsBase
	{

		public AmazonMobileAdsDefault() { }

		protected override void Init() { }

		protected override string NativeAreAdsEqualJson(string jsonMessage) { }

		protected override string NativeCloseFloatingBannerAdJson(string jsonMessage) { }

		protected override string NativeCreateFloatingBannerAdJson(string jsonMessage) { }

		protected override string NativeCreateInterstitialAdJson(string jsonMessage) { }

		protected override string NativeEnableGeoLocationJson(string jsonMessage) { }

		protected override string NativeEnableLoggingJson(string jsonMessage) { }

		protected override string NativeEnableTestingJson(string jsonMessage) { }

		protected override string NativeIsInterstitialAdReadyJson(string jsonMessage) { }

		protected override string NativeLoadAndShowFloatingBannerAdJson(string jsonMessage) { }

		protected override string NativeLoadInterstitialAdJson(string jsonMessage) { }

		protected override string NativeRegisterApplicationJson(string jsonMessage) { }

		protected override string NativeSetApplicationKeyJson(string jsonMessage) { }

		protected override string NativeShowInterstitialAdJson(string jsonMessage) { }

		protected override void RegisterCallback() { }

		protected override void RegisterCrossPlatformTool() { }

		protected override void RegisterEventListener() { }

	}

	private abstract class AmazonMobileAdsDelegatesBase : AmazonMobileAdsBase
	{
		private const string CrossPlatformTool; //Field offset: 0x0
		protected CallbackDelegate callbackDelegate; //Field offset: 0x10
		protected CallbackDelegate eventDelegate; //Field offset: 0x18

		protected AmazonMobileAdsDelegatesBase() { }

		protected override void Init() { }

		protected abstract void NativeInit() { }

		protected abstract void NativeRegisterCallback(CallbackDelegate callback) { }

		protected abstract void NativeRegisterCrossPlatformTool(string crossPlatformTool) { }

		protected abstract void NativeRegisterEventListener(CallbackDelegate callback) { }

		protected override void RegisterCallback() { }

		protected override void RegisterCrossPlatformTool() { }

		protected override void RegisterEventListener() { }

		public override void UnityFireEvent(string jsonMessage) { }

	}

	private class Builder
	{
		internal static readonly IAmazonMobileAds instance; //Field offset: 0x0

		private static Builder() { }

		public Builder() { }

	}

	protected delegate CallbackDelegate
	{

		public CallbackDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string jsonMessage, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string jsonMessage) { }

	}

	private static AmazonLogger logger; //Field offset: 0x0
	private static readonly Dictionary<string, IDelegator> callbackDictionary; //Field offset: 0x8
	private static readonly object callbackLock; //Field offset: 0x10
	private static readonly Dictionary<string, List<IDelegator>> eventListeners; //Field offset: 0x18
	private static readonly object eventLock; //Field offset: 0x20

	public static IAmazonMobileAds Instance
	{
		 get { } //Length: 78
	}

	private static AmazonMobileAdsImpl() { }

	private AmazonMobileAdsImpl() { }

	public abstract void AddAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

	public abstract void AddAdDismissedListener(AdDismissedDelegate responseDelegate) { }

	public abstract void AddAdExpandedListener(AdExpandedDelegate responseDelegate) { }

	public abstract void AddAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

	public abstract void AddAdLoadedListener(AdLoadedDelegate responseDelegate) { }

	public abstract void AddAdResizedListener(AdResizedDelegate responseDelegate) { }

	public abstract IsEqual AreAdsEqual(AdPair adPair) { }

	public static void callback(string jsonMessage) { }

	private static void callbackCaller(Dictionary<string, object> response, string callerId) { }

	public abstract void CloseFloatingBannerAd(Ad ad) { }

	public abstract Ad CreateFloatingBannerAd(Placement placement) { }

	public abstract Ad CreateInterstitialAd() { }

	public abstract void EnableGeoLocation(ShouldEnable shouldEnable) { }

	public abstract void EnableLogging(ShouldEnable shouldEnable) { }

	public abstract void EnableTesting(ShouldEnable shouldEnable) { }

	public static void FireEvent(string jsonMessage) { }

	public static IAmazonMobileAds get_Instance() { }

	public abstract IsReady IsInterstitialAdReady() { }

	public abstract LoadingStarted LoadAndShowFloatingBannerAd(Ad ad) { }

	public abstract LoadingStarted LoadInterstitialAd() { }

	public abstract void RegisterApplication() { }

	public abstract void RemoveAdCollapsedListener(AdCollapsedDelegate responseDelegate) { }

	public abstract void RemoveAdDismissedListener(AdDismissedDelegate responseDelegate) { }

	public abstract void RemoveAdExpandedListener(AdExpandedDelegate responseDelegate) { }

	public abstract void RemoveAdFailedToLoadListener(AdFailedToLoadDelegate responseDelegate) { }

	public abstract void RemoveAdLoadedListener(AdLoadedDelegate responseDelegate) { }

	public abstract void RemoveAdResizedListener(AdResizedDelegate responseDelegate) { }

	public abstract void SetApplicationKey(ApplicationKey applicationKey) { }

	public abstract AdShown ShowInterstitialAd() { }

	public abstract void UnityFireEvent(string jsonMessage) { }

}
