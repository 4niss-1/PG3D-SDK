namespace Facebook.Unity.Mobile.Android;

internal sealed class AndroidFacebook : MobileFacebook
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<string, string>, string> <>9__76_0; //Field offset: 0x8
		public static Func<KeyValuePair<string, string>, object> <>9__76_1; //Field offset: 0x10
		public static Func<KeyValuePair<string, string>, string> <>9__77_0; //Field offset: 0x18
		public static Func<KeyValuePair<string, string>, object> <>9__77_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <CreateTournament>b__76_0(KeyValuePair<string, string> pair) { }

		internal object <CreateTournament>b__76_1(KeyValuePair<string, string> pair) { }

		internal string <ShareTournament>b__77_0(KeyValuePair<string, string> pair) { }

		internal object <ShareTournament>b__77_1(KeyValuePair<string, string> pair) { }

	}

	private class JavaMethodCall`1
	{
		private AndroidFacebook androidImpl; //Field offset: 0x0

		public JavaMethodCall`1(AndroidFacebook androidImpl, string methodName) { }

		public override void Call(MethodArguments args = null) { }

	}

	private bool limitEventUsage; //Field offset: 0x28
	private IAndroidWrapper androidWrapper; //Field offset: 0x30
	private string userID; //Field offset: 0x38
	[CompilerGenerated]
	private string <KeyHash>k__BackingField; //Field offset: 0x40

	private string KeyHash
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override bool LimitEventUsage
	{
		 get { } //Length: 5
		 set { } //Length: 108
	}

	public override string SDKName
	{
		 get { } //Length: 44
	}

	public override string SDKVersion
	{
		 get { } //Length: 87
	}

	public AndroidFacebook() { }

	public AndroidFacebook(IAndroidWrapper androidWrapper, CallbackManager callbackManager) { }

	public override void ActivateApp(string appId) { }

	public override void AppEventsLogEvent(string logEvent, Nullable<float> valueToSum, Dictionary<string, object> parameters) { }

	public override void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters) { }

	public override void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, Nullable<int> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	private void CallFB(string method, string args) { }

	public override void CancelSubscription(string purchaseToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public override void ChooseGamingContext(List<string> filters, int minSize, int maxSize, FacebookDelegate<IChooseGamingContextResult> callback) { }

	public override void ConsumePurchase(string purchaseToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	public override void CreateGamingContext(string playerID, FacebookDelegate<ICreateGamingContextResult> callback) { }

	public override void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<string, string> data, FacebookDelegate<ITournamentResult> callback) { }

	public override AuthenticationToken CurrentAuthenticationToken() { }

	public override Profile CurrentProfile() { }

	public override void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public override void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	public override void GameLoadComplete(FacebookDelegate<IGameLoadCompleteResult> callback) { }

	public override bool get_LimitEventUsage() { }

	public override string get_SDKName() { }

	public override string get_SDKVersion() { }

	private static IAndroidWrapper GetAndroidWrapper() { }

	public override void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public override void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public override void GetCurrentGamingContext(FacebookDelegate<IGetCurrentGamingContextResult> callback) { }

	public override void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public override void GetPayload(FacebookDelegate<IPayloadResult> callback) { }

	public override void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public override void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public override void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public override void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public override void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public void Init(string appId, string clientToken, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete) { }

	public override void InitCloudGame(FacebookDelegate<IInitCloudGameResult> callback) { }

	public override bool IsImplicitPurchaseLoggingEnabled() { }

	public override void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public override void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public override void LogInWithPublishPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback) { }

	public override void LogInWithReadPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback) { }

	public override void LogOut() { }

	public override void OnIAPReady(FacebookDelegate<IIAPReadyResult> callback) { }

	public void OnLoginStatusRetrieved(ResultContainer resultContainer) { }

	public override void OpenAppStore(FacebookDelegate<IOpenAppStoreResult> callback) { }

	public override void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public override void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public override void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public override void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public override void PurchaseSubscription(string productID, FacebookDelegate<ISubscriptionResult> callback) { }

	public override void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	[CompilerGenerated]
	private void set_KeyHash(string value) { }

	public override void set_LimitEventUsage(bool value) { }

	public override void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public override void ShareTournament(int score, Dictionary<string, string> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public override void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public override void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public override void SwitchGamingContext(string gamingContextID, FacebookDelegate<ISwitchGamingContextResult> callback) { }

	public override void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public override void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

}
