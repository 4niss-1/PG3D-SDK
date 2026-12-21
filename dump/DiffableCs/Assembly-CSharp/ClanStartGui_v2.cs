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

		internal void 万丐上丄丞一丒下丗(GameObject i) { }

		internal void 三丄专七丌丟一丆丂(GameObject i) { }

		internal void 下丟丞上丏丏丄一丐() { }

		internal void 丛丅三丒丞一丙丐丐(GameObject i) { }

	}

	[CompilerGenerated]
	private sealed class 三一与业专三与世丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanStartGui_v2 <>4__this; //Field offset: 0x20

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
		public 三一与业专三与世丙(int <>1__state) { }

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
	private sealed class 且丈丄丒丒丗丙丟丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public ClanStartGui_v2 <>4__this; //Field offset: 0x28
		private Task<丗与世丟世三丟丈不> <findClanServerTask>5__2; //Field offset: 0x30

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
		public 且丈丄丒丒丗丙丟丙(int <>1__state) { }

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
	private static ClanStartGui_v2 <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x0
	internal static bool 丗丞东丏业与丝丅万; //Field offset: 0x8
	private bool 丒丟丅三丗丙丐丗丞; //Field offset: 0x50
	private List<丞上东丌丗丂三丑丐> 丏丕东丁丌丁丄丅丅; //Field offset: 0x58
	private List<丞上东丌丗丂三丑丐> 丐上丒万丑丘丕丟丝; //Field offset: 0x60
	private ClanSearchWrapGridItem 丝上丙丗丆丅丄丐丟; //Field offset: 0x68
	private string 一一丘七丈丒世丟丄; //Field offset: 0x70
	private List<丟丅下世丗丏丛丅与> 丄丁丈专丁东专三丘; //Field offset: 0x78
	private List<String> 七三丘且丅丌东万业; //Field offset: 0x80
	private bool 丁下丈丞上且不丅丒; //Field offset: 0x88
	private bool 七丈世万丟丏世三丝; //Field offset: 0x89
	private Action 东丏业丑下不丈丌七; //Field offset: 0x90
	private bool 世丅丄丟丛丈丝万丌; //Field offset: 0x98
	private Coroutine 东丆上丆下丒世丝丏; //Field offset: 0xA0
	private long 下业与三丗专与丄三; //Field offset: 0xA8
	private Coroutine 丛丐丘丂世丒丟丑丙; //Field offset: 0xB0
	private CancellationTokenSource 丟不七丒丟丞不万丂; //Field offset: 0xB8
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
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x158

	internal static ClanStartGui_v2 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	private bool 丙七丄世丗丏丏与丗
	{
		private get { } //Length: 8
		private set { } //Length: 7
	}

	public ClanStartGui_v2() { }

	private void Awake() { }

	public void BackToSearchTab() { }

	public void ForceShowTutorial() { }

	public virtual void JoinClanFromSearch(string 万专万丄丐业世丐东) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnSearchInputSubmit() { }

	public void OpenInvitesTab() { }

	public virtual void ShowJoinRequestDialogFromSearch(ClanSearchWrapGridItem 丗丁丌丕世与一专丏) { }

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

	private void 一丁丁丁东丙万丏丐() { }

	private void 丁丛丌上世万下丄七() { }

	private void 丁丟上丗丏丙丝世与(bool 丏丅丙丁丈丈不丆东) { }

	private void 丂七丗下上东丈丒丌(int 世七丟丄丟丈丕丏丝, int 丄且丙丐上丞丅且丅) { }

	private void 丂丄丟东丑丟不丂丞(string 丅丆丏丄七丂丑世七) { }

	[IteratorStateMachine(typeof(且丈丄丒丒丗丙丟丙))]
	private IEnumerator 七一丗东丄丂丒丙业(CancellationToken 丏丙七丙丘与丅丏不) { }

	private void 丄丅丛三丕丄丆丏丁() { }

	private void 丅丄丈丆业上上不上(string 丅丆丏丄七丂丑世七) { }

	internal void 丅丈与东与丈业万丄() { }

	private void 丆七丝丝上丄丞万丅(int 丘一万一上丒七丌与, string 业丑丞世丝丟丞丂丕) { }

	private void 丆丆业万丘与三丛丆() { }

	private void 丆丆东丂丏丌丈丟丛() { }

	private void 丆丑丒丗不下丟七丝(int 丘一万一上丒七丌与, string 不丅万丌下丁丌东丆) { }

	private void 丆丘丏世丑丒丈一丏(一上丗上丒不丒丈与 丁万东丅丟东丗丅丌) { }

	private void 万专丛且丘丝且与丗(string 丅丆丏丄七丂丑世七) { }

	private void 三丘一丆丄且丒万丈() { }

	private void 上七专丗东一三丟东(List<丟丅下世丗丏丛丅与> 一丂且丏丞三丄且与) { }

	private void 上丏且东丂七三丂且(string 丅丆丏丄七丂丑世七) { }

	private void 下上丁专丙一丝丟丞() { }

	private bool 丌丂一丅丆丘丌丙不() { }

	private void 与丈七丕丁且三世丂() { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(ClanStartGui_v2 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丐丄丞七世万丒丗三() { }

	[CompilerGenerated]
	internal static ClanStartGui_v2 专丅丈丅丗七一丕丛() { }

	private void 专丐丁下万七丄一不() { }

	private void 专丐丆丅丄丌世丈上(UILabel 七万丆东丒丂丐丈丂, string 丁业丞万丌丄丘丕上) { }

	private void 专世且下丒丏丏专七(一上丗上丒不丒丈与 丁万东丅丟东丗丅丌) { }

	private void 且七丐丝七丒丞丕丑() { }

	private void 世一与与丏丈丟业三() { }

	private void 世万丁不不丅丈丒丕() { }

	private void 世上丝不一世丁丒丌() { }

	private void 丘一丅丌丑上丆上业() { }

	private void 丘丏七与专丅七丘东(丄丏丌万专丂下下丟 丅丆丏丄七丂丑世七) { }

	private void 丙丈丁且东三一丛丑(与丗丅与丛上丗丂且 上丙下丞丐丌丟丑专) { }

	private void 业一丝不下丘丏一上() { }

	internal void 业丈七下丛上丙不丕(bool 不万万丏专丏丁业丆) { }

	private void 丛丁一不丑丘丞丅丙(List<丟丅下世丗丏丛丅与> 一丂且丏丞三丄且与) { }

	private void 丛丗丈丘上丟丟专丞(UILabel 七万丆东丒丂丐丈丂) { }

	private void 丛世丕丕丑丒且专专() { }

	private void 东不丗丄丞丞丁下上(string 丑丕万丂不上丟与且) { }

	private void 东世与丒且丅且不丒(string 丏丏丆丂丒一万世丆) { }

	private void 丝丄丛东丂一丗丅三() { }

	private void 丝世业丂万下丑且丅() { }

	private void 丝丙一丁丗七万丁下(bool 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(三一与业专三与世丙))]
	private IEnumerator 丞且丛专一丅业专专() { }

	private void 丟丄丙丞下七丂丞丙() { }

	private bool 丟丈世丞丏丒丟专丈() { }

}
