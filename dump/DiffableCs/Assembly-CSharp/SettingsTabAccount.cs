//Type is in global namespace

internal sealed class SettingsTabAccount : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丂丁专丌丈上丐丛丟
	{
		public bool authenticationCompleted; //Field offset: 0x10
		public bool authenticationSuccessful; //Field offset: 0x11

		public 丂丁专丌丈上丐丛丟() { }

		internal void 丆丑丏丘丌万丕丐且(bool success) { }

	}

	[CompilerGenerated]
	private sealed class 丄七上丝丗世丕丑三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丄七上丝丗世丕丑三(int <>1__state) { }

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
	private struct 丐且且丕与丙丙丒丗 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SettingsTabAccount <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<丈丂丄丟专丌三丟丆> <>u__1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<ConsentForm> <>u__2; //Field offset: 0x28
		private TaskAwaiter<ConsentStatus> <>u__3; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 东丟上丕三丘七丂丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private 丂丁专丌丈上丐丛丟 <>8__1; //Field offset: 0x20
		public SettingsTabAccount <>4__this; //Field offset: 0x28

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
		public 东丟上丕三丘七丂丆(int <>1__state) { }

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

	[SerializeField]
	private GameObject twoButtonsContainer; //Field offset: 0x50
	[SerializeField]
	private UIButton manageSubscriptionsButton; //Field offset: 0x58
	[SerializeField]
	private UIButton syncSmallButton; //Field offset: 0x60
	public UIButton syncButton; //Field offset: 0x68
	public UILabel syncButtonLabel; //Field offset: 0x70
	[SerializeField]
	private UIButton adsTargetButton; //Field offset: 0x78
	[SerializeField]
	private GameObject adsTargetChecked; //Field offset: 0x80
	[Header("CubicId")]
	[SerializeField]
	private GameObject cubicIdLoginContainer; //Field offset: 0x88
	[SerializeField]
	private GameObject cubicIdLogoutContainer; //Field offset: 0x90
	[SerializeField]
	private GameObject cubicIdDisabledLoginButton; //Field offset: 0x98
	[Header("Popups")]
	[SerializeField]
	private GameObject _popupsContainer; //Field offset: 0xA0
	[SerializeField]
	private GameObject _logoutConfirmPopup; //Field offset: 0xA8
	[SerializeField]
	private GameObject _newsInfoPopup; //Field offset: 0xB0
	[SerializeField]
	private GameObject _faqPopup; //Field offset: 0xB8
	private bool 丙下丆丄且上世丂东; //Field offset: 0xC0

	private static bool 七丘丒丙丄东与丞丛
	{
		private get { } //Length: 64
	}

	public SettingsTabAccount() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Start() { }

	public void U_CloseFaq() { }

	public void U_CloseLogoutConfirm() { }

	public void U_CloseNewsInfo() { }

	public void U_LogoutCubicId() { }

	public void U_OpenCubicId() { }

	public void U_OpenFaq() { }

	public void U_OpenLogoutConfirm() { }

	public void U_OpenNewsInfo() { }

	public void U_ShowPrivatePolicy() { }

	public void U_ShowTermsOfUse() { }

	internal static void 丂且丕丟丙丗世丑丁() { }

	private void 丄丁一丒一丅业丝丒() { }

	[IteratorStateMachine(typeof(东丟上丕三丘七丂丆))]
	private IEnumerator 丈七丝丕丏七丐下丄() { }

	private static bool 上不世且丆世丟丌丘() { }

	[IteratorStateMachine(typeof(丄七上丝丗世丕丑三))]
	private static IEnumerator 上业丄丈丅万专丙丑() { }

	[AsyncStateMachine(typeof(丐且且丕与丙丙丒丗))]
	private UniTask 丌丆丄丈三丆一且丏() { }

	private void 与与丁世丅丝丄丙丅() { }

	private void 丏上业下与丞丙丈与(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丏丑丗丁丝丈三丙一() { }

	private void 丐丗一丕丂丆丈丂丂() { }

	internal static void 丑丅丅上丆丟丂丂丅() { }

	private void 专丏丙上万与且上不(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 业丁下一丅万丈丟丘(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal static void 业七丘上丗世丆丒丅() { }

	private void 丛下丏丐七丒丛上丞(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

}
