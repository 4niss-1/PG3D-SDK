//Type is in global namespace

public sealed class RewardWindowBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丂丄丛丞丈丆七专丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardWindowBase <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丂丄丛丞丈丆七专丅(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private static Action 丗东与且七与丁下丝; //Field offset: 0x0
	private const string 丂世丒丞丒丞东丁一; //Field offset: 0x0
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
	private Func<string> <且丘丐丌世一专世丌>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private bool <三丛且丟上丁丄下专>k__BackingField; //Field offset: 0x138
	private bool 丞丐丙上下且丘丗丐; //Field offset: 0x139
	[CompilerGenerated]
	private string <丑丁万丟丄丏丝丈丄>k__BackingField; //Field offset: 0x140
	[HideInInspector]
	public Animator animatorLevel; //Field offset: 0x148
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x150
	private float 丕世丈丈三丘丑与七; //Field offset: 0x158
	private 丘丌丒丄丆一丕丐一 丅丝丆与丞丒丝丆一; //Field offset: 0x15C
	private 丘丌丒丄丆一丕丐一 丒专丗业丘丑丝丒丒; //Field offset: 0x160

	internal static event Action 丗东与且七与丁下丝
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	private string 下一丛丄丘丙丒万丂
	{
		 get { } //Length: 114
	}

	internal 丘丌丒丄丆一丕丐一 下东下丅七丁丅丛丄
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public bool 与且丘上下丕丕丅丕
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public string 丑业丕一丈世丞丞业
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	internal 丘丌丒丄丆一丕丐一 丗三丁丛丐丛丒丛万
	{
		 set { } //Length: 13
	}

	internal 丘丌丒丄丆一丕丐一 世丄丈万七丐七万下
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public Func<string> 丘丌不丟丒丒丟业丌
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool 业七丗丐丛上七丝七
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public RewardWindowBase() { }

	private void Awake() { }

	public bool get_CollectOnlyNoShare() { }

	[CompilerGenerated]
	public string get_EventTitle() { }

	[CompilerGenerated]
	public bool get_HasReward() { }

	[CompilerGenerated]
	public Func<string> get_twitterStatus() { }

	public void HandleContinueButton() { }

	public void HandleContinueButtonNoHide() { }

	public void HandleFacebookButton() { }

	public void HandleShareToggle(UIToggle 丘一丑业丝下丂世丕) { }

	public void HandleTwitterButton() { }

	public void Hide() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_CollectOnlyNoShare(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_EventTitle(string 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_HasReward(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_twitterStatus(Func<string> 丁丗世下七丒丑丏丒) { }

	public void ShowAuthorizationFailed() { }

	public void ShowAuthorizationSucceded() { }

	private void Start() { }

	public void StartCoinsStarterAnimation() { }

	public void StartGemsStarterAnimation() { }

	private void Update() { }

	[CompilerGenerated]
	internal static void 七东且万七丂上丞丌(Action 丁丗世下七丒丑丏丒) { }

	internal 丘丌丒丄丆一丕丐一 丄丘丗丟丗世丟丙上() { }

	internal void 丅世丗三丛万丌丛丞(丘丌丒丄丆一丕丐一 丁丗世下七丒丑丏丒) { }

	private void 万丐上丁丞丅丟丒且() { }

	private bool 上丑丌丘丏上丙丙丂() { }

	internal void 下七丟丘丂且丒上丏(丘丌丒丄丆一丕丐一 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 下丗丗上丙丅丑丑丟() { }

	private void 丌与丈丙丏丝丒丁七() { }

	[CompilerGenerated]
	private void 不丂东丘丝丏丟不上() { }

	internal void 与与丕丂世东丐东丕(丘丌丒丄丆一丕丐一 丁丗世下七丒丑丏丒) { }

	private void 丑三丄丕一丛丝七丗(bool 丌下下丕东业丑丐丑) { }

	[CompilerGenerated]
	internal static void 丒专不丕丑丑业丗丈(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丒东七丞丏丒丐与丂() { }

	[CompilerGenerated]
	private void 专业丏丕丑丘丈与丕() { }

	internal 丘丌丒丄丆一丕丐一 且万业与业七丂万不() { }

	[CompilerGenerated]
	private void 丘一上丁专丛与专七() { }

	private bool 业东与且专丟丒丞专() { }

	private void 东丁丌丞上丑丁三丐() { }

	[IteratorStateMachine(typeof(丂丄丛丞丈丆七专丅))]
	private IEnumerator 丞丆丆上丘丂丌专丝() { }

	private string 丟丒丂丁七丘丂七与() { }

}
