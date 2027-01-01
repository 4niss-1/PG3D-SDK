//Type is in global namespace

internal sealed class ClanStartGui_v2 : ClanMainSearchGui
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject> <>9__49_0; //Field offset: 0x8
		public static Action<GameObject> <>9__50_0; //Field offset: 0x10
		public static Action<GameObject> <>9__53_0; //Field offset: 0x18
		public static Action <>9__67_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void 丄丈丛丙丁丄丄一丟(GameObject i) { }

		internal void 与丂丂东丒专丂且丒(GameObject i) { }

		internal void 且丏丏万丝丞专丑丕() { }

		internal void 丞丌丌且丙业丂丁丘(GameObject i) { }

	}

	[CompilerGenerated]
	private sealed class 不丒丅专丒业丝不业 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public ClanStartGui_v2 <>4__this; //Field offset: 0x28
		private Task<世丏丗丁一万三丆万> <findClanServerTask>5__2; //Field offset: 0x30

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
		public 不丒丅专丒业丝不业(int <>1__state) { }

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
	private sealed class 丘丞东三三三一丞丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanStartGui_v2 <>4__this; //Field offset: 0x20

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
		public 丘丞东三三三一丞丄(int <>1__state) { }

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
	private static ClanStartGui_v2 <专且丈且下下丏上丂>k__BackingField; //Field offset: 0x0
	internal static bool 一丕丕且丞丄丒丕丏; //Field offset: 0x8
	private bool 业丙上丄三丐不三上; //Field offset: 0x50
	private List<不世丈且丌丒丟丌丕> 不业丛业丑丛与丂丘; //Field offset: 0x58
	private List<不世丈且丌丒丟丌丕> 丌丝丆丁世丏丂丁一; //Field offset: 0x60
	private ClanSearchWrapGridItem 丐丅世丏丏丕丞世三; //Field offset: 0x68
	private string 丛一丌丙丘上七丁丟; //Field offset: 0x70
	private List<不丅三丞丒世万七丐> 上一丝不丌丟丅丐东; //Field offset: 0x78
	private List<string> 丈丟不三丅不东一丈; //Field offset: 0x80
	private bool 丄丟不上七丆丑三且; //Field offset: 0x88
	private bool 丁且丟丞丂七一上丙; //Field offset: 0x89
	private Action 与丝丟丕丗专上丂万; //Field offset: 0x90
	private bool 丂丕不丂万丂丄丝丈; //Field offset: 0x98
	private Coroutine 丘丞一不丄下丌丌世; //Field offset: 0xA0
	private long 丗与丝与丄丞丘且东; //Field offset: 0xA8
	private Coroutine 丑东业丄丐丈丏丌丆; //Field offset: 0xB0
	private CancellationTokenSource 上丛东专专与丙专丆; //Field offset: 0xB8
	[SerializeField]
	private SimpleBunner _findAndJoinClanAwaitBanner; //Field offset: 0xC0
	[SerializeField]
	private UILabel searchInfoMessageLabel; //Field offset: 0xC8
	[SerializeField]
	private UILabel ClanCreateButtonText; //Field offset: 0xD0
	[SerializeField]
	private UILabel DescriptionLabel; //Field offset: 0xD8
	[SerializeField]
	private PopupList chooseRegionPopup; //Field offset: 0xE0
	[SerializeField]
	private GameObject searchForRegionIsEmptyGameObject; //Field offset: 0xE8
	[SerializeField]
	private UIButton searchWorldwideButton; //Field offset: 0xF0
	[Header("Search")]
	[SerializeField]
	private GameObject searchTabContainer; //Field offset: 0xF8
	[SerializeField]
	private UIInput searchInput; //Field offset: 0x100
	[SerializeField]
	private UIToggle searchToggleButton; //Field offset: 0x108
	[SerializeField]
	private DynamicWrapGrid searchWrapGrid; //Field offset: 0x110
	[Header("Request clan")]
	[SerializeField]
	private GameObject joinRequestDialogObj; //Field offset: 0x118
	[SerializeField]
	private UIInput joinRequestMessageInput; //Field offset: 0x120
	[SerializeField]
	private LoadingButton joinRequestSendButton; //Field offset: 0x128
	[Header("Invites GUI")]
	[SerializeField]
	private UILabel invitesInfoMessageLabel; //Field offset: 0x130
	[SerializeField]
	private GameObject invitesNotif; //Field offset: 0x138
	[SerializeField]
	private GameObject invitesTab; //Field offset: 0x140
	[SerializeField]
	private DynamicWrapGrid invitesWrapGrid; //Field offset: 0x148
	[Header("Hard interface disabled")]
	[SerializeField]
	private List<GameObject> disabledUnHardUI; //Field offset: 0x150
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x158

	private bool 丝丛丁一三丟东上丆
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	internal static ClanStartGui_v2 丞丙丞丈东丝丛丅专
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public ClanStartGui_v2() { }

	private void Awake() { }

	public void BackToSearchTab() { }

	public void ForceShowTutorial() { }

	public override void JoinClanFromSearch(string 丄上丞丆世上丈丑丑) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnSearchInputSubmit() { }

	public void OpenInvitesTab() { }

	public override void ShowJoinRequestDialogFromSearch(ClanSearchWrapGridItem 丂丐丒丄丂丘丑万东) { }

	public void U_BackRequest() { }

	public void U_BackRequest_RequestWindow() { }

	public void U_CancelFindAndJoinClan() { }

	public void U_ClearSearchInput() { }

	public void U_CloseFindAndJoinClanWindow() { }

	public void U_CloseJoinRequstDialogClick() { }

	public void U_CreateClick() { }

	public void U_FindAndJoinClan() { }

	public void U_SearchClansWithAnyRegion() { }

	public void U_SendJoinRequestButtonClick() { }

	private bool 一丙丝丕丄三丟丅丟() { }

	[CompilerGenerated]
	private void 一丛专丂丈丞世丄丑() { }

	private void 丁丈专丂上七且丅七(string 丛且丈丕丅上下世不) { }

	private void 丁丝丒丄丛丞七丒下() { }

	private void 丂丈东世丛丈东世世() { }

	internal void 丂与万世丅丝丒丑专(bool 三且与丌丙一丛与业) { }

	private void 七丐丗专不丛三且丛() { }

	private void 七丟七七丈丘与丂三(丆丙业丅世丝且丄丂 丘丛丄丐不丄丐丝一) { }

	private void 丄不丕丂丌丞万三丘() { }

	private void 丄丏七丅丛且业丕丒() { }

	private void 丅丐丐丏丗丆丌丕丙(丂丗丑丗丏丐丝与丏 丄下下且七丆丌丁丛) { }

	private void 万丌专丁三东且世不(string 丛且丈丕丅上下世不) { }

	private void 万丙丅七三丒丈三专(string 丛且丈丕丅上下世不) { }

	private void 丈万且七丕三上且丕(int 与丈丞与丄下三丕丟, string 七上业丄丙七三丏下) { }

	private void 丈下丂上万世不一丛() { }

	private void 丈丗丄丏一丟丕丕不(bool 丁丗世下七丒丑丏丒) { }

	private void 丈丙上不东丙丞七丄(int 万丙丘专丑专丌专丞, int 丐业丁丞不丕且与七) { }

	private void 三丈丆世一丘上丆下(List<不丅三丞丒世万七丐> 丈丞丑丝世丄丆丒七) { }

	private void 三丈上东丗世丅万丅(string 丆丒丁丏丂业世丏丆) { }

	private void 三丑丅丂丐丘丕丈丑() { }

	private void 上丗一丏专丏丛不丌(bool 不世丕丏七丏丝专一) { }

	private void 下丁不东丄丁丈东丕() { }

	private void 下丂世丟业上丏万不(List<不丅三丞丒世万七丐> 丈丞丑丝世丄丆丒七) { }

	[IteratorStateMachine(typeof(不丒丅专丒业丝不业))]
	private IEnumerator 下七下下丟万且三丈(CancellationToken 专丒丕三丛丆丛丑丌) { }

	private void 下丑三丈万且不三专(丂丗丑丗丏丐丝与丏 丄下下且七丆丌丁丛) { }

	private void 丌丒丗丕丁下丄万丁(丝丞下丙丙丈丁丏丕 丛且丈丕丅上下世不) { }

	private void 丌专丛丒东丙一丒丂() { }

	[CompilerGenerated]
	internal static ClanStartGui_v2 与丟丏丏丌丛丟专丝() { }

	private void 丏丏专丙丄丆丏丈一() { }

	[IteratorStateMachine(typeof(丘丞东三三三一丞丄))]
	private IEnumerator 丐业丕丅丑丕丛一丛() { }

	private void 丑丁七丗丈丑丘丗丂() { }

	private void 丑下丒丅且丌且且丅(UILabel 东丄丗丕丆丅丟丌丑) { }

	[CompilerGenerated]
	private static void 丑下丟东丌丟丕丝丑(ClanStartGui_v2 丁丗世下七丒丑丏丒) { }

	private void 丒丒丗一丗丟上七丆() { }

	private void 丗七下丏丅不丁丛丕() { }

	private void 且七丒丙上丆丛丕丙() { }

	private void 且丆丅万丈且丈丐丁() { }

	private void 丕世丂丝丒丐丏世一(UILabel 东丄丗丕丆丅丟丌丑, string 丄七丏丝万万丈三且) { }

	private void 世丝下丞丈丕一丁下(string 丛且丈丕丅上下世不) { }

	private void 丘一三丞丆丆专与丒(string 七丑七丙万万丘上丕) { }

	internal void 丘丗丈丞一七世丘丟() { }

	private void 丘丙丑丄丄业丅丟专() { }

	private void 丙丁丗丅专丈丘丅上(int 与丈丞与丄下三丕丟, string 七丛丑世上丂丆与丘) { }

	private void 丛专丘三东一上丈丟() { }

	private void 丞一丛且专丝丝七三() { }

	private bool 丟丞丅业业丞上七丁() { }

	private void 丟丟丝丟丕丄丙下丄() { }

}
