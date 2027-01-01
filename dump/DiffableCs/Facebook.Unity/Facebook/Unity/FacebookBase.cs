namespace Facebook.Unity;

internal abstract class FacebookBase : IFacebookImplementation, IFacebook, IFacebookWindows, IFacebookResultHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, bool> <>9__41_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ValidateAppRequestArgs>b__41_0(string toWhom) { }

	}

	private InitDelegate onInitCompleteDelegate; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Initialized>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CallbackManager <CallbackManager>k__BackingField; //Field offset: 0x20

	protected CallbackManager CallbackManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool Initialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public abstract bool LimitEventUsage
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public virtual bool LoggedIn
	{
		 get { } //Length: 143
	}

	public abstract string SDKName
	{
		 get { } //Length: 0
	}

	public virtual string SDKUserAgent
	{
		 get { } //Length: 82
	}

	public abstract string SDKVersion
	{
		 get { } //Length: 0
	}

	protected FacebookBase(CallbackManager callbackManager) { }

	[CompilerGenerated]
	private void <OnInitComplete>b__35_0(ILoginResult result) { }

	public abstract void ActivateApp(string appId = null) { }

	public void API(string query, HttpMethod method, WWWForm formData, FacebookDelegate<IGraphResult> callback) { }

	public void API(string query, HttpMethod method, IDictionary<string, string> formData, FacebookDelegate<IGraphResult> callback) { }

	public abstract void AppEventsLogEvent(string logEvent, Nullable<float> valueToSum, Dictionary<string, object> parameters) { }

	public abstract void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters) { }

	public abstract void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, Nullable<int> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public abstract void CancelSubscription(string purchaseToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public abstract void ConsumePurchase(string productToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	private IDictionary<string, string> CopyByValue(IDictionary<string, string> data) { }

	public abstract void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<string, string> data, FacebookDelegate<ITournamentResult> callback) { }

	public abstract void CurrentProfile(FacebookDelegate<IProfileResult> callback) { }

	public abstract Profile CurrentProfile() { }

	public abstract void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public abstract void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	[CompilerGenerated]
	protected CallbackManager get_CallbackManager() { }

	[CompilerGenerated]
	public bool get_Initialized() { }

	public abstract bool get_LimitEventUsage() { }

	public virtual bool get_LoggedIn() { }

	public abstract string get_SDKName() { }

	public virtual string get_SDKUserAgent() { }

	public abstract string get_SDKVersion() { }

	public abstract void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public abstract void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public abstract void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	private Uri GetGraphUrl(string query) { }

	public abstract void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public abstract void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public abstract void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public abstract void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public abstract void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public virtual void Init(InitDelegate onInitComplete) { }

	public abstract void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public abstract void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public abstract void LogInWithPublishPermissions(IEnumerable<string> scope, FacebookDelegate<ILoginResult> callback) { }

	public abstract void LogInWithReadPermissions(IEnumerable<string> scope, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogOut() { }

	public abstract void OnAppRequestsComplete(ResultContainer resultContainer) { }

	protected virtual void OnAuthResponse(LoginResult result) { }

	public abstract void OnGetAppLinkComplete(ResultContainer resultContainer) { }

	public virtual void OnInitComplete(ResultContainer resultContainer) { }

	public abstract void OnLoginComplete(ResultContainer resultContainer) { }

	public void OnLogoutComplete(ResultContainer resultContainer) { }

	public abstract void OnShareLinkComplete(ResultContainer resultContainer) { }

	public abstract void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public abstract void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public abstract void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public abstract void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public abstract void PurchaseSubscription(string productToken, FacebookDelegate<ISubscriptionResult> callback) { }

	public abstract void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	[CompilerGenerated]
	private void set_CallbackManager(CallbackManager value) { }

	[CompilerGenerated]
	public void set_Initialized(bool value) { }

	public abstract void set_LimitEventUsage(bool value) { }

	public abstract void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public abstract void ShareTournament(int score, Dictionary<string, string> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public abstract void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public abstract void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public abstract void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, string travelId, FacebookDelegate<IMediaUploadResult> callback) { }

	public abstract void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, string travelId, FacebookDelegate<IMediaUploadResult> callback) { }

	protected void ValidateAppRequestArgs(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<string> to = null, IEnumerable<object> filters = null, IEnumerable<string> excludeIds = null, Nullable<int> maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null) { }

}
