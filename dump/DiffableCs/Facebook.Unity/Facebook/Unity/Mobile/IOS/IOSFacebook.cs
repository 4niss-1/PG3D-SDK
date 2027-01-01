namespace Facebook.Unity.Mobile.IOS;

internal class IOSFacebook : MobileFacebook
{
	private class NativeDict
	{
		[CompilerGenerated]
		private int <NumEntries>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private string[] <Keys>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private string[] <Values>k__BackingField; //Field offset: 0x20

		public string[] Keys
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int NumEntries
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string[] Values
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public NativeDict() { }

		[CompilerGenerated]
		public string[] get_Keys() { }

		[CompilerGenerated]
		public int get_NumEntries() { }

		[CompilerGenerated]
		public string[] get_Values() { }

		[CompilerGenerated]
		public void set_Keys(string[] value) { }

		[CompilerGenerated]
		public void set_NumEntries(int value) { }

		[CompilerGenerated]
		public void set_Values(string[] value) { }

	}

	private bool limitEventUsage; //Field offset: 0x28
	private IIOSWrapper iosWrapper; //Field offset: 0x30
	private string userID; //Field offset: 0x38

	public override bool LimitEventUsage
	{
		 get { } //Length: 5
		 set { } //Length: 93
	}

	public override bool LoggedIn
	{
		 get { } //Length: 211
	}

	public override string SDKName
	{
		 get { } //Length: 44
	}

	public override string SDKVersion
	{
		 get { } //Length: 73
	}

	public IOSFacebook() { }

	public IOSFacebook(IIOSWrapper iosWrapper, CallbackManager callbackManager) { }

	public override void ActivateApp(string appId) { }

	private int AddCallback(FacebookDelegate<T> callback) { }

	public override void AppEventsLogEvent(string logEvent, Nullable<float> valueToSum, Dictionary<string, object> parameters) { }

	public override void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<string, object> parameters) { }

	public override void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<string> to, IEnumerable<object> filters, IEnumerable<string> excludeIds, Nullable<int> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public override void ChooseGamingContext(List<string> filters, int minSize, int maxSize, FacebookDelegate<IChooseGamingContextResult> callback) { }

	public override void CreateGamingContext(string playerID, FacebookDelegate<ICreateGamingContextResult> callback) { }

	public override AuthenticationToken CurrentAuthenticationToken() { }

	public override Profile CurrentProfile() { }

	public override void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public override void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	public override bool get_LimitEventUsage() { }

	public override bool get_LoggedIn() { }

	public override string get_SDKName() { }

	public override string get_SDKVersion() { }

	public override void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public override void GetCurrentGamingContext(FacebookDelegate<IGetCurrentGamingContextResult> callback) { }

	public override void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	private static IIOSWrapper GetIOSWrapper() { }

	public override void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public void Init(string appId, bool frictionlessRequests, string iosURLSuffix, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete) { }

	public override bool IsImplicitPurchaseLoggingEnabled() { }

	public override void LogInWithPublishPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback) { }

	public override void LogInWithReadPermissions(IEnumerable<string> permissions, FacebookDelegate<ILoginResult> callback) { }

	public override void LogOut() { }

	private static NativeDict MarshallDict(Dictionary<string, object> dict) { }

	public override void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public override void set_LimitEventUsage(bool value) { }

	public override void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public override void SwitchGamingContext(string gamingContextID, FacebookDelegate<ISwitchGamingContextResult> callback) { }

	public override void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public override void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

}
