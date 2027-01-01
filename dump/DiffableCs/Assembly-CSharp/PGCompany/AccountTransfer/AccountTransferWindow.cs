namespace PGCompany.AccountTransfer;

internal sealed class AccountTransferWindow : MonoBehaviour, 下丆丝上下丅丞丗丌
{
	[CompilerGenerated]
	private sealed class 丅下专丆丒丅丕丈丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<万下丂专且三与丗丘> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 丅下专丆丒丅丕丈丁(int <>1__state) { }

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
	private sealed class 丛世丑下不丛不下业 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<丑专丝丗丝丝丈且丄> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 丛世丑下不丛不下业(int <>1__state) { }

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
	private sealed class 东丙万丅不丘专丈不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task<下上丏下丒丕丘丙丑> task; //Field offset: 0x20
		public AccountTransferWindow <>4__this; //Field offset: 0x28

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
		public 东丙万丅不丘专丈不(int <>1__state) { }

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

	private 上丕上丌丅丙东丏丆 与丕丂三丂丛丑丂业; //Field offset: 0x20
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
	private bool 且丌丏万且一丌世世; //Field offset: 0x130
	private bool 丞世专不丅丅丄不丄; //Field offset: 0x131
	private bool 下丒且世丈丟且丅丁; //Field offset: 0x132
	private bool 丆七上丁丕丗丆丞三; //Field offset: 0x133
	private bool 三三丝七丕丙一丞丁; //Field offset: 0x134
	private bool 且丗丑丘丞万不丝丒; //Field offset: 0x135
	private bool 丂丏一丌下上丝丈丂; //Field offset: 0x136
	private bool 不丛丌丌业丌下专上; //Field offset: 0x137
	private bool 丈一业业丑丒丌东业; //Field offset: 0x138
	private bool 不丏下丅一下丅丙丌; //Field offset: 0x139
	private string 丒丄东丙丞丏丛丑丄; //Field offset: 0x140
	private Coroutine 丁丟丂丛东丅丕丙一; //Field offset: 0x148
	private Coroutine 丅丁东专万且丗东业; //Field offset: 0x150
	private Coroutine 七丄丈丏丆丛与丝世; //Field offset: 0x158
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x160

	public AccountTransferWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ApplyCode(UIInput 不一不丗丟丛与且丌) { }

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

	private void 七七下丂丑世丈丄下() { }

	private void 丄下丑丂丁业丅丗业() { }

	[IteratorStateMachine(typeof(丅下专丆丒丅丕丈丁))]
	private IEnumerator 丄不专一丒丛丗丑专(Task<万下丂专且三与丗丘> 世丝丐丌丄三不丌丁) { }

	private 丂丟上上丂上万下万 丅丟下丆丏丟上丗万() { }

	[IteratorStateMachine(typeof(东丙万丅不丘专丈不))]
	private IEnumerator 丆丂丌丄与丘下七丄(Task<下上丏下丒丕丘丙丑> 世丝丐丌丄三不丌丁) { }

	private void 丆七世丛丅丛丟丕丟() { }

	private void 丆丏丂世丁丐丌丈丟() { }

	private void 丆丝丒丆东丞与世丏() { }

	private void 万且丁丒丒丝丑丕丙() { }

	[IteratorStateMachine(typeof(丛世丑下不丛不下业))]
	private IEnumerator 丈东丟万上万丈下丞(Task<丑专丝丗丝丝丈且丄> 世丝丐丌丄三不丌丁) { }

	private void 三丄丟丏下丌丆三七() { }

	private void 三丆丝丑丄丛丗丘丘() { }

	private void 与丟上丒丕丝世不丞() { }

	private void 丏专世三万七一不丝() { }

	private void 丑丗下丄丛与丏丐丄() { }

	private void 丑丛丗业且丌七丆丈() { }

	private void 丒丁一业东丁上专万() { }

	private void 丒丘丈丙丈不丈丕丏() { }

	private void 丒丟下下丌且丄下万() { }

	private 丂丟上上丂上万下万 丕不丗世丕丐三丞一() { }

	private void 世下世一丆丏与丙丘() { }

	private void 业专上丐丙世丆且丂() { }

	private void 东丏七丗上丗东丆丂(上丕上丌丅丙东丏丆 丈业丁丄业业上一万) { }

}
