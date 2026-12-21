//Type is in global namespace

internal sealed class PrivateClanChatController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__34_0; //Field offset: 0x8
		public static Comparison<丁丝丌丈丅丟万丛丛> <>9__53_0; //Field offset: 0x10
		public static Comparison<Transform> <>9__53_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 丅丐不丟丗丂丅丂丅(Transform x, Transform y) { }

		internal int 不下丏丒不丂上丙丆(丁丝丌丈丅丟万丛丛 x, 丁丝丌丈丅丟万丛丛 y) { }

		internal bool 专下丑丘丝三丂不丕(string x) { }

	}

	[CompilerGenerated]
	private sealed class 丆上七丒丐丛丅丏专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateClanChatController <>4__this; //Field offset: 0x20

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
		public 丆上七丒丐丛丅丏专(int <>1__state) { }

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
	private sealed class 丏下丆丌丒万丙丈丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateClanChatController <>4__this; //Field offset: 0x20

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
		public 丏下丆丌丒万丙丈丂(int <>1__state) { }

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

	internal static PrivateClanChatController 下专专丆丞下东丂万; //Field offset: 0x0
	[SerializeField]
	private GameObject _playerUiPrefab; //Field offset: 0x50
	[SerializeField]
	private GameObject _messageUiPrefab; //Field offset: 0x58
	internal GameObject 丒丗丐三丛专万丞丏; //Field offset: 0x60
	[SerializeField]
	private Transform _leftInputAnchor; //Field offset: 0x68
	[SerializeField]
	private Transform bottomAnchor; //Field offset: 0x70
	[SerializeField]
	private UIPanel _playersScrollPanel; //Field offset: 0x78
	[SerializeField]
	private UIWrapContent _playersWrapContent; //Field offset: 0x80
	[SerializeField]
	private UIScrollView _playersScrollView; //Field offset: 0x88
	public string SelectedPlayerID; //Field offset: 0x90
	[SerializeField]
	private UIPanel _messagesScrollPanel; //Field offset: 0x98
	[SerializeField]
	private UITable _messagesTable; //Field offset: 0xA0
	[SerializeField]
	private UIScrollView _messegesScrollView; //Field offset: 0xA8
	[SerializeField]
	private MyUIInput _sendMessageInput; //Field offset: 0xB0
	[SerializeField]
	private UIButton _sendMessageButton; //Field offset: 0xB8
	[SerializeField]
	private UIPanel _smilesPanel; //Field offset: 0xC0
	[SerializeField]
	private Transform _smilesButtonsContainer; //Field offset: 0xC8
	[SerializeField]
	private Transform _smilePanelTransform; //Field offset: 0xD0
	[SerializeField]
	private GameObject _showSmileButton; //Field offset: 0xD8
	[SerializeField]
	private GameObject _hideSmileButton; //Field offset: 0xE0
	[SerializeField]
	private GameObject _buySmileButton; //Field offset: 0xE8
	private bool 丒丆丗丑七丌不与世; //Field offset: 0xF0
	public bool _isBoughtSmile; //Field offset: 0xF1
	private float 丐丈丙丙丌东丈丏不; //Field offset: 0xF4
	private float 东丛且丒丝上且业专; //Field offset: 0xF8
	private float 三丘下丒丅下丑丌丘; //Field offset: 0xFC
	private float 下丞丗下丛丐丏丅丌; //Field offset: 0x100
	private List<String> 七丗业丕丂万丝上丞; //Field offset: 0x108
	private FriendPrevInChatItem 丛丞世丏丕丁丄三丂; //Field offset: 0x110
	private List<丁丝丌丈丅丟万丛丛> 万下三丟上丁丗丙世; //Field offset: 0x118
	private List<PrivateMessageItem> 丁一丛丁一丛丈万业; //Field offset: 0x120
	private UISprite 业丛丈丁丐丟丛丏丒; //Field offset: 0x128
	private UIWidget 丝万丐丏一下丁且丟; //Field offset: 0x130
	private bool 三丑与下丙丐丈丂丈; //Field offset: 0x138

	internal FriendPrevInChatItem 上丌东与七与下与丕
	{
		internal get { } //Length: 8
	}

	private static PrivateClanChatController() { }

	public PrivateClanChatController() { }

	private void Awake() { }

	public void BuySmileOnClick() { }

	public void HideSmilePannel() { }

	public void HideSmilePannelOnClick() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnKeyboardHide() { }

	public void OnKeyboardVisible() { }

	public void SendMessageFromInput() { }

	public void SendPrivateMessage() { }

	public void SendSmile(string 丒业且下下丌与丄丅) { }

	public void SetSelectedPlayer(string 丐丕丂丛与上丏丕下, bool 丆丂丑丙与丆世丒世 = true) { }

	public void ShowSmilePannelOnClick() { }

	private void Update() { }

	public void UpdateFriendItemsInfoAndSort() { }

	private int 丁丄丐七上丄且丅万(string 且三业与丅一丐丒丝, string 丞丘丞丒丅三三丞丅) { }

	private void 丁丛丐不丘万丁丌一() { }

	private void 丂丘不且丄丌丌且丟(FriendPrevInChatItem 丐丛丆丂与丙丕万专) { }

	private string 丂丞三业与丛世下丝(DateTime 丙丈丑丙丑丘丆丕丙) { }

	internal void 七丏丅一丑丏丂与三() { }

	private void 七且丙上丈上下三丐(float 业丝丟丑与丑专丘丅) { }

	private void 丄丏且一世丅丅丒丞(string 丂下下丛丄专下下丐, 丁丝丌丈丅丟万丛丛 与丏丂万一丌不万丂) { }

	private void 丅丏不丁上东丝丏丛() { }

	private void 丆丁丆丆丄丞丏东丒() { }

	internal bool 万丐丆不一丈丏世丄() { }

	private void 丈丏丝丞丆七丁丌丈(GameObject 东丂东下丂与下丂与, int 与丄丂丐丐丁丞万丆, int 丘丏丙万东丆万下与) { }

	private void 丈丘三且万专不丁丘(PrivateMessageItem 且丕专且丒丑业世丙) { }

	private void 三丐不丈业丟丙丟丂() { }

	[IteratorStateMachine(typeof(丆上七丒丐丛丅丏专))]
	private IEnumerator 上丁丅丁丒业丈东丛() { }

	[IteratorStateMachine(typeof(丏下丆丌丒万丙丈丂))]
	private IEnumerator 不丆专万七与东七上() { }

	private void 且丐丌丞丒丟世丕丝() { }

	private void 丕丄东万丑三世不专() { }

	private void 世丁丐丁丕三丙与丌() { }

	private void 世万丑丝下丂上东丏() { }

	private void 丘丛七丁丟丒丄丁丗(string 丘丅上一丕七丏下下) { }

	private void 丙一丝不不一丞丗一() { }

	internal FriendPrevInChatItem 东丗丅丟三丙丑与东() { }

	private void 丟丅丗丒一与丏丙下() { }

}
