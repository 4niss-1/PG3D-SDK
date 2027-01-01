namespace Facebook.Unity.Canvas;

internal sealed class CanvasFacebook : FacebookBase, ICanvasFacebookImplementation, IFacebook, IFacebookWindows, ICanvasFacebookResultHandler, IFacebookResultHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Callback<ResultContainer> <>9__40_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <OnFacebookAuthResponseChange>b__40_0(ResultContainer formattedResponse) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public ResultContainer result; //Field offset: 0x10
		public Callback<ResultContainer> callback; //Field offset: 0x18

		public <>c__DisplayClass47_0() { }

		internal void <FormatAuthResponse>b__0(IGraphResult r) { }

	}

	private class CanvasUIMethodCall`1
	{
		private CanvasFacebook canvasImpl; //Field offset: 0x0
		private string callbackMethod; //Field offset: 0x0

		public CanvasUIMethodCall`1(CanvasFacebook canvasImpl, string methodName, string callbackMethod) { }

		public override void Call(MethodArguments args) { }

		private void UI(string method, MethodArguments args, FacebookDelegate<T> callback = null) { }

	}

	private string appId; //Field offset: 0x28
	private string appLinkUrl; //Field offset: 0x30
	private ICanvasJSWrapper canvasJSWrapper; //Field offset: 0x38
	private HideUnityDelegate onHideUnityDelegate; //Field offset: 0x40
	[CompilerGenerated]
	private bool <LimitEventUsage>k__BackingField; //Field offset: 0x48

	public override bool LimitEventUsage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override string SDKName
	{
		 get { } //Length: 44
	}

	public override string SDKUserAgent
	{
		 get { } //Length: 702
	}

	public override string SDKVersion
	{
		 get { } //Length: 70
	}

	public CanvasFacebook() { }

	public CanvasFacebook(ICanvasJSWrapper canvasJSWrapper, CallbackManager callbackManager) { }

	[CompilerGenerated]
	private void <OnLoginComplete>b__37_0(ResultContainer formattedResponse) { }

	public override void ActivateApp(string appId) { }

	public override void AppEventsLogEvent(string logEvent, Nullable<float> valueToSum, Dictionary<string, object> parameters) { }

	public override void AppEventsLogPurchase(float purchaseAmount, string currency, Dictionary<string, object> parameters) { }

	public override void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, Nullable<int> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public override void CancelSubscription(string productToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public override void ConsumePurchase(string productToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	public override void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<string, string> data, FacebookDelegate<ITournamentResult> callback) { }

	public override void CurrentProfile(FacebookDelegate<IProfileResult> callback) { }

	public override Profile CurrentProfile() { }

	public override void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public override void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	private static void FormatAuthResponse(ResultContainer result, Callback<ResultContainer> callback) { }

	[CompilerGenerated]
	public override bool get_LimitEventUsage() { }

	public override string get_SDKName() { }

	public override string get_SDKUserAgent() { }

	public override string get_SDKVersion() { }

	public override void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	private static ICanvasJSWrapper GetCanvasJSWrapper() { }

	public override void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public override void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public override void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public override void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public override void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public override void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public override void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public void Init(string appId, bool cookie, bool logging, bool status, bool xfbml, string channelUrl, string authResponse, bool frictionlessRequests, string javascriptSDKLocale, bool loadDebugJSSDK, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete) { }

	public override void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public override void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public override void LogInWithPublishPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback) { }

	public override void LogInWithReadPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback) { }

	public override void LogOut() { }

	public override void OnAppRequestsComplete(ResultContainer resultContainer) { }

	public void OnFacebookAuthResponseChange(ResultContainer resultContainer) { }

	public override void OnGetAppLinkComplete(ResultContainer message) { }

	public void OnHideUnity(bool isGameShown) { }

	public override void OnLoginComplete(ResultContainer result) { }

	public void OnPayComplete(ResultContainer resultContainer) { }

	public override void OnShareLinkComplete(ResultContainer resultContainer) { }

	public void OnUrlResponse(string url) { }

	public override void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public override void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public override void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public override void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public override void PurchaseSubscription(string productID, FacebookDelegate<ISubscriptionResult> callback) { }

	public override void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	[CompilerGenerated]
	public override void set_LimitEventUsage(bool value) { }

	public override void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public override void ShareTournament(int score, Dictionary<string, string> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public override void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public override void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public override void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public override void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

}
