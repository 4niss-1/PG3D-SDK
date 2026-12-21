namespace PGCompany.AccountTransfer;

internal sealed class AccountTransferWindow : MonoBehaviour, 三万丁三丂丗三下不
{
	[CompilerGenerated]
	private sealed class 丒万丌丆不业丞一一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<丒丐七丂丐丟丐丟上> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 丒万丌丆不业丞一一(int <>1__state) { }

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
	private sealed class 专三丄丌丒世丕丄不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<丅丗丐丙七七丒丝丅> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 专三丄丌丒世丕丄不(int <>1__state) { }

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
	private sealed class 世丒丞丈丐七丈上丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<丄三丆七世且万万丒> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 世丒丞丈丐七丈上丙(int <>1__state) { }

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

	private 世不万丌丅三专一丒 丞丗丕不丈丈丝丂一; //Field offset: 0x20
	[SerializeField]
	private GameObject _transferWindow; //Field offset: 0x28
	[SerializeField]
	private GameObject _helpWindow; //Field offset: 0x30
	[SerializeField]
	private GameObject _confirmTransferWindow; //Field offset: 0x38
	[SerializeField]
	private GameObject _transferCompleteWindow; //Field offset: 0x40
	[SerializeField]
	private GameObject _tapToApplyCode; //Field offset: 0x48
	[SerializeField]
	private GameObject _tapToRequestCode; //Field offset: 0x50
	[SerializeField]
	private GameObject _requestingCode; //Field offset: 0x58
	[SerializeField]
	private GameObject _requestCodeFail; //Field offset: 0x60
	[SerializeField]
	private GameObject _requestCodeSuccess; //Field offset: 0x68
	[SerializeField]
	private GameObject _requestedCodeExpired; //Field offset: 0x70
	[SerializeField]
	private GameObject _enterCode; //Field offset: 0x78
	[SerializeField]
	private GameObject _enteredCodeExpired; //Field offset: 0x80
	[SerializeField]
	private GameObject _enteredPlatformAlreadyExists; //Field offset: 0x88
	[SerializeField]
	private GameObject _yourPlatformAlreadyLinked; //Field offset: 0x90
	[SerializeField]
	private GameObject _applyCodeButton; //Field offset: 0x98
	[SerializeField]
	private GameObject _applyingCodeButton; //Field offset: 0xA0
	[SerializeField]
	private UILabel _requestedCodeLabel; //Field offset: 0xA8
	[SerializeField]
	private TimerUI _requestedCodeTimer; //Field offset: 0xB0
	[SerializeField]
	private UITexture _requestedCodeTimerTexture; //Field offset: 0xB8
	[SerializeField]
	private GameObject _confirmWindowConfirmButton; //Field offset: 0xC0
	[SerializeField]
	private GameObject _confirmWindowConfirmButtonWait; //Field offset: 0xC8
	[SerializeField]
	private GameObject _chooseProgressWindow; //Field offset: 0xD0
	[SerializeField]
	private ProgressViewBase _progressViewLocal; //Field offset: 0xD8
	[SerializeField]
	private ProgressViewBase _progressViewRemote; //Field offset: 0xE0
	[SerializeField]
	private GameObject _possibleLossLocalProgressWindow; //Field offset: 0xE8
	[SerializeField]
	private GameObject _propposeToRebindGameCenterWindow; //Field offset: 0xF0
	[SerializeField]
	private ProgressViewBase _progressViewPossibleLoss; //Field offset: 0xF8
	[SerializeField]
	private ProgressViewBase _progressViewProposal; //Field offset: 0x100
	[SerializeField]
	private GameObject _applyCodeContainer; //Field offset: 0x108
	[SerializeField]
	private GameObject _requestCodeContainer; //Field offset: 0x110
	[SerializeField]
	private UIButton _requestCodeButton; //Field offset: 0x118
	[SerializeField]
	private UITable _table; //Field offset: 0x120
	[SerializeField]
	private UIWidget _windowBackground; //Field offset: 0x128
	private bool 世不丄东世丄丑世专; //Field offset: 0x130
	private bool 与业丘七一三丐丈且; //Field offset: 0x131
	private bool 丗丗丞丙丕万与丅业; //Field offset: 0x132
	private bool 丄丂世丛丗丟丟丏丒; //Field offset: 0x133
	private bool 丄业丝东丁三丆丘丛; //Field offset: 0x134
	private bool 上丐不且与三上丏丅; //Field offset: 0x135
	private bool 丈三丈丗丘丄丘上七; //Field offset: 0x136
	private bool 丝丈丝专丘丏丗丙三; //Field offset: 0x137
	private bool 丄丞丂丒丑业一丅丝; //Field offset: 0x138
	private bool 丑丆丈丙且业上丑丌; //Field offset: 0x139
	private string 丙且专丑丈万丟丘丏; //Field offset: 0x140
	private Coroutine 与三丘丈丗七丐东一; //Field offset: 0x148
	private Coroutine 丈世丒丌与世一丆丅; //Field offset: 0x150
	private Coroutine 专丂丒且上丑东丂丒; //Field offset: 0x158
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x160

	public AccountTransferWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ApplyCode(UIInput 丝与丁世丞下丈丛丑) { }

	public void U_ChooseProgressCancel() { }

	public void U_ChooseProgressConfirm() { }

	public void U_Close() { }

	public void U_CloseHelp() { }

	public void U_ConfirmTransferCancel() { }

	public void U_ConfirmTransferConfirm() { }

	public void U_ContactSupport() { }

	public void U_Copy() { }

	public void U_DoNotRebindGameCenter() { }

	public void U_Help() { }

	public void U_PossibleLossProgress() { }

	public void U_RebindGameCenter() { }

	public void U_RequestCode() { }

	public void U_TapToApplyCode() { }

	public void U_TransferCompleteContinue() { }

	private override void 一三且业丁丝丙七丑() { }

	private 东丟丝一丑丘丄丅丐 丁丂丂东丌一丙丅丂() { }

	private void 丁丐丈丛丒与丝丘丒() { }

	[IteratorStateMachine(typeof(丒万丌丆不业丞一一))]
	private IEnumerator 丂世丞丆上七且业上(Task<丒丐七丂丐丟丐丟上> 丗三丞丑丐业与丄丐) { }

	private void 七下丑下业丟丝丁丅() { }

	private void 丄丐丁丛下东专丐与() { }

	private void 丅且丐丂世万丗下万() { }

	private void 丆世丐丌丘丒丁丆丕() { }

	private void 丈丈丒上丘丐丗上丅() { }

	private void 上七丒丄三下丞一丂() { }

	private void 上下丞丕上东丈丌不() { }

	private 东丟丝一丑丘丄丅丐 不丙丞世丙丁丏丑丂() { }

	[IteratorStateMachine(typeof(世丒丞丈丐七丈上丙))]
	private IEnumerator 不东丄与丟七丝且丛(Task<丄三丆七世且万万丒> 丗三丞丑丐业与丄丐) { }

	private void 与东世三与丞丒三东() { }

	private void 丏丅丈丂万一丒丒丄() { }

	private void 丏万丂三丐丕丄不丝() { }

	private void 丏且丒丁丝七不三万() { }

	[IteratorStateMachine(typeof(专三丄丌丒世丕丄不))]
	private IEnumerator 丏世万丟丑丐丈下丆(Task<丅丗丐丙七七丒丝丅> 丗三丞丑丐业与丄丐) { }

	private void 专丆丛万一丈万上丈() { }

	private void 丕丌万丝丘丂丛七丙() { }

	private void 东一且丒丒世东与丏() { }

	private override void 东上丐丙下丗丘丛万(世不万丌丅三专一丒 丕丌七丞下丙丞丅丐) { }

	private void 丟丕丐丝丝丐且丄丅() { }

}
