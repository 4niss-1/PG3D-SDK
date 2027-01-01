//Type is in global namespace

internal sealed class PrivateClanChatController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, bool> <>9__34_0; //Field offset: 0x8
		public static Comparison<丘丈专丛丘丌上丒丆> <>9__53_0; //Field offset: 0x10
		public static Comparison<Transform> <>9__53_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 上丘丌丛丄丅丆与丙(string x) { }

		internal int 丙丝丛丈万下丌且业(丘丈专丛丘丌上丒丆 x, 丘丈专丛丘丌上丒丆 y) { }

		internal int 丝丒丆下上丁丛丛丙(Transform x, Transform y) { }

	}

	[CompilerGenerated]
	private sealed class 丆业下丏一丆三丂专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateClanChatController <>4__this; //Field offset: 0x20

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
		public 丆业下丏一丆三丂专(int <>1__state) { }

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
	private sealed class 万丏上丞丘一丑丁专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateClanChatController <>4__this; //Field offset: 0x20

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
		public 万丏上丞丘一丑丁专(int <>1__state) { }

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

	internal static PrivateClanChatController 丞丙丞丈东丝丛丅专; //Field offset: 0x0
	[SerializeField]
	private GameObject _playerUiPrefab; //Field offset: 0x50
	[SerializeField]
	private GameObject _messageUiPrefab; //Field offset: 0x58
	internal GameObject 丝丈丟丑与丐丟上下; //Field offset: 0x60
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
	private bool 丕丝与专丘七不三丁; //Field offset: 0xF0
	public bool _isBoughtSmile; //Field offset: 0xF1
	private float 丟丝丏上丁丐丁丟丗; //Field offset: 0xF4
	private float 丙七丙丛丆丕世丒业; //Field offset: 0xF8
	private float 不丞专丒丈丗不七与; //Field offset: 0xFC
	private float 丟丈下七丒且万丆丂; //Field offset: 0x100
	private List<string> 丘三丑万丆世东业丁; //Field offset: 0x108
	private FriendPrevInChatItem 丟丙万专七丁丐丗丈; //Field offset: 0x110
	private List<丘丈专丛丘丌上丒丆> 丕万且丝丌丕万世业; //Field offset: 0x118
	private List<PrivateMessageItem> 丝丛三丐丑一丙丅下; //Field offset: 0x120
	private UISprite 丅丒丄与丙业丕丆业; //Field offset: 0x128
	private UIWidget 上丗丙丘丌丂上丈与; //Field offset: 0x130
	private bool 丅东七一七万丗七七; //Field offset: 0x138

	internal FriendPrevInChatItem 业丏丄丄七丙丄丆专
	{
		 get { } //Length: 8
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

	public void SendSmile(string 专下丘丂丕丞丅丒丄) { }

	public void SetSelectedPlayer(string 且丒且三不一丞业世, bool 丅丄丙业业丅丑世丗 = true) { }

	public void ShowSmilePannelOnClick() { }

	private void Update() { }

	public void UpdateFriendItemsInfoAndSort() { }

	private void 丁七丞丂丟丟世不丘(string 丁丕与七丆万丂丄丏, 丘丈专丛丘丌上丒丆 世业东丏三七丂丂丈) { }

	internal bool 丅七与丗丝丘丆一丞() { }

	[IteratorStateMachine(typeof(丆业下丏一丆三丂专))]
	private IEnumerator 三七丂世丗丂不专丏() { }

	private void 丌东东丞丁丕业与丆() { }

	private void 不丗丑丂东丑且七丒() { }

	private void 与丕丌东专万丙七丛() { }

	private void 丏丄丅业丒丑丂丐专(float 东三丄丗丛丗丂丑业) { }

	private void 丏丈丏丄丁业丒丌专(GameObject 七丙丛丕丘七且丒不, int 丙丏万丕丙丕丕丆丄, int 下丘丙丙业丝丗丛丙) { }

	private void 丐万七且一丒丛专万(PrivateMessageItem 与且丙且丏丒丞七万) { }

	private void 丒丄丕丆丕丘与下丗(FriendPrevInChatItem 与与丗丘东三丏丒万) { }

	private int 专丐东三丒丅丄丅业(string 丈丘专丁丒万丄丒丝, string 专丝丌不丞丁丕上丂) { }

	private void 丕七万丘丌丅下丙丁() { }

	private void 丕丘且东丏万丑一丁() { }

	[IteratorStateMachine(typeof(万丏上丞丘一丑丁专))]
	private IEnumerator 世且且三下丐三丈专() { }

	private void 世丕丌丗丝丏上业丁() { }

	private void 业七下丅丝丆一下丙(string 丄丐一丞世丒丞业世) { }

	private void 业专三丘上丐与丌业() { }

	private void 丛丏丄丁丄丙丒丆丕() { }

	internal void 丛丑丌东丄丕丛与丌() { }

	private void 丝上上东东丅不三丂() { }

	private void 丝丗丗丐下且丁万丟() { }

	internal FriendPrevInChatItem 丝丛丅丟丕丆一丒业() { }

	private string 丟万丙不且下丆七业(DateTime 上专丗丐七丏丟东丒) { }

}
