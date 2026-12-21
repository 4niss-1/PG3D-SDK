//Type is in global namespace

public sealed class RewardWindowBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 七上丛业丗业上丙上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardWindowBase <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 七上丛业丗业上丙上(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private static Action 丐丐三丝丐七业一丙; //Field offset: 0x0
	private const string 丈丈丁三东丏万丕丂; //Field offset: 0x0
	public bool ShowLoginsButton; //Field offset: 0x20
	public GameObject connectToSocialContainer; //Field offset: 0x28
	public List<UILabel> connectToSocial; //Field offset: 0x30
	public UIWidget containerWidget; //Field offset: 0x38
	public float widgetExpanded; //Field offset: 0x40
	public float widgetCollapsed; //Field offset: 0x44
	public float widgetNoConnectToSocial; //Field offset: 0x48
	public UIButton facebook; //Field offset: 0x50
	public UIButton twitter; //Field offset: 0x58
	public UIButton continueButton; //Field offset: 0x60
	public UIButton hideButton; //Field offset: 0x68
	public UIButton facebookNoReward; //Field offset: 0x70
	public UIButton twitterNoReward; //Field offset: 0x78
	public UIButton continueAndShare; //Field offset: 0x80
	public UIButton collect; //Field offset: 0x88
	public UIButton collectAndShare; //Field offset: 0x90
	public UIGrid innerGrid; //Field offset: 0x98
	public ToggleButton share; //Field offset: 0xA0
	public GameObject shareContainer; //Field offset: 0xA8
	public bool shouldHideExpGui; //Field offset: 0xB0
	public GameObject soundsController; //Field offset: 0xB8
	[Header("Not Connected")]
	public Vector3 continue_NotConnected; //Field offset: 0xC0
	[Header("Not Connected")]
	public Vector3 facebook_NotConnected; //Field offset: 0xCC
	[Header("Not Connected")]
	public Vector3 twitter_NotConnected; //Field offset: 0xD8
	[Header("Twitter Connected")]
	public Vector3 continue_TwiiterConnected; //Field offset: 0xE4
	[Header("Twitter Connected")]
	public Vector3 facebook_TwiiterConnected; //Field offset: 0xF0
	[Header("Facebook Connected")]
	public Vector3 continue_FacebookConnected; //Field offset: 0xFC
	[Header("Facebook Connected")]
	public Vector3 twitter_FacebookConnected; //Field offset: 0x108
	[Header("All Connected")]
	public Vector3 continue_AllConnected; //Field offset: 0x114
	public Action shareAction; //Field offset: 0x120
	public Action customHide; //Field offset: 0x128
	[CompilerGenerated]
	private Func<String> <丛丑丒丟丅丘丕且丑>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private bool <七东丙丁丛丈与丁且>k__BackingField; //Field offset: 0x138
	private bool 丐一丒业丈丗丛丑丕; //Field offset: 0x139
	[CompilerGenerated]
	private string <丞丅丏丅与丟丏丆万>k__BackingField; //Field offset: 0x140
	[HideInInspector]
	public Animator animatorLevel; //Field offset: 0x148
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x150
	private float 丁丁世丅与一三丌丘; //Field offset: 0x158
	private 东东万上丁且丐丈三 上业业与丅丂丐丗丆; //Field offset: 0x15C
	private 东东万上丁且丐丈三 丆丈丄业丘丕丈丛与; //Field offset: 0x160

	internal static event Action 丐丐三丝丐七业一丙
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	public bool 丁丏丙世丁专丕丝七
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Func<String> 丂不丙丆世丗丂与丆
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool 丅丐东丅丛业世东不
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	internal 东东万上丁且丐丈三 上丆丆专业丆业丝丕
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public string 丑丞丛丆与三上一丆
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	internal 东东万上丁且丐丈三 且丝丝东丆丌丗丙与
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	internal 东东万上丁且丐丈三 业丛丕下一业丒丞丂
	{
		internal set { } //Length: 13
	}

	private string 丝丅丂丑一丟丕世专
	{
		private get { } //Length: 114
	}

	public RewardWindowBase() { }

	private void Awake() { }

	public bool get_CollectOnlyNoShare() { }

	[CompilerGenerated]
	public string get_EventTitle() { }

	[CompilerGenerated]
	public bool get_HasReward() { }

	[CompilerGenerated]
	public Func<String> get_twitterStatus() { }

	public void HandleContinueButton() { }

	public void HandleContinueButtonNoHide() { }

	public void HandleFacebookButton() { }

	public void HandleShareToggle(UIToggle 上丙与丟丑丈丄丞万) { }

	public void HandleTwitterButton() { }

	public void Hide() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_CollectOnlyNoShare(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void set_EventTitle(string 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void set_HasReward(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void set_twitterStatus(Func<String> 丒丂丐丘丂三丅丐丕) { }

	public void ShowAuthorizationFailed() { }

	public void ShowAuthorizationSucceded() { }

	private void Start() { }

	public void StartCoinsStarterAnimation() { }

	public void StartGemsStarterAnimation() { }

	private void Update() { }

	internal void 一丌专与与丌丛丏丝(东东万上丁且丐丈三 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 一专丘丙丈丞丕万丝() { }

	internal 东东万上丁且丐丈三 丂一丟一东丞丂世万() { }

	[CompilerGenerated]
	private void 丄丄且丁丘丄万业丌() { }

	internal void 丅丝丑丙丗丅且不丘(东东万上丁且丐丈三 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丆丛且丛七丞丈丌丗(Action 丒丂丐丘丂三丅丐丕) { }

	private void 万丂丘丒下丟丁丟丝(bool 世丈丙丕一丙丙丁不) { }

	internal 东东万上丁且丐丈三 万丄丛上业丆丝丘丆() { }

	[CompilerGenerated]
	private void 万丏一丘万万且与丏() { }

	private void 丌不丑业丙丁且丌世() { }

	[CompilerGenerated]
	internal static void 不丅丕丑丏丑且且东(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 与丅丙丞业丆丏丅东(东东万上丁且丐丈三 丒丂丐丘丂三丅丐丕) { }

	private void 与世丐丕世三丟丕专() { }

	[IteratorStateMachine(typeof(七上丛业丗业上丙上))]
	private IEnumerator 丏丗专万丌下丑丅丐() { }

	private void 丏业丘上丕万丂一下() { }

	[CompilerGenerated]
	private void 丐丅丙丝丅一丗丈东() { }

	private bool 丒丈专丑丒丐丞万丈() { }

	private string 且丅丞世三且丝丝丟() { }

	[CompilerGenerated]
	private void 丕丁丘与丐业业丙三() { }

	private bool 丞丟且丅丑业万丗丙() { }

}
