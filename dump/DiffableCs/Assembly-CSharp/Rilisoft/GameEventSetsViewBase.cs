namespace Rilisoft;

internal abstract class GameEventSetsViewBase : MonoBehaviour, 丏丆丑且一三不丌丂, 丛与丆丘世丅丌丛丄, 上丁丆专与丐且丙丝, 一丌丒与业丛丁丏不<丁不一丒丂丗丆东丂, 不三万三一丑丁丏丆>
{
	[CompilerGenerated]
	private sealed class 丗丟丅丙丈不上专丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewBase <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 丗丟丅丙丈不上专丅(int <>1__state) { }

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
	private static Action 丝丘丟丆丘丌且丞丈; //Field offset: 0x0
	protected static readonly Dictionary<string, string> 与世丈丂东丐丏下上; //Field offset: 0x8
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x20
	[CompilerGenerated]
	private 丁不一丒丂丗丆东丂 <世丐丗丁丛一下丝上>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private 不三万三一丑丁丏丆 <丛丄丄且东万不丗丘>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Action<万丙丁丙丐不丗三与> 丑丈丆世丒丏丛万丅; //Field offset: 0x38
	private BankShopViewGuiElement 上丈丈丒且一丑东与; //Field offset: 0x40
	[SerializeField]
	private UILabel _timeLeftLabel; //Field offset: 0x48
	[SerializeField]
	private GameObject _bankHolder; //Field offset: 0x50
	[SerializeField]
	protected GameEventRewardView _rewardView; //Field offset: 0x58
	[SerializeField]
	protected Transform _subWindowsPlaceHolder; //Field offset: 0x60

	public event Action<万丙丁丙丐不丗三与> 丑丈丆世丒丏丛万丅
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal static event Action 丝丘丟丆丘丌且丞丈
	{
		[CompilerGenerated]
		 add { } //Length: 238
		[CompilerGenerated]
		 remove { } //Length: 238
	}

	internal abstract string 丁丄丞业丕世丝丈丆
	{
		 get { } //Length: 0
	}

	public 丁不一丒丂丗丆东丂 丄一万三不东丒丂东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual bool 丕三与丂丂万下丏丝
	{
		 get { } //Length: 35
	}

	public virtual 不三万三一丑丁丏丆 东业丛丛不上丐丈与
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public GameEventRewardView 丞丆丞一丕丅丟丛一
	{
		 get { } //Length: 5
	}

	private static GameEventSetsViewBase() { }

	protected GameEventSetsViewBase() { }

	[CompilerGenerated]
	public void add_OnVisibilityChanged(Action<万丙丁丙丐不丗三与> 丁丗世下七丒丑丏丒) { }

	public virtual bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public 丁不一丒丂丗丆东丂 get_Context() { }

	[CompilerGenerated]
	public virtual 不三万三一丑丁丏丆 get_Parameter() { }

	public GameEventRewardView get_RewardView() { }

	public virtual void HideWindow() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnVisibilityChanged(Action<万丙丁丙丐不丗三与> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public virtual void set_Parameter(不三万三一丑丁丏丆 丁丗世下七丒丑丏丒) { }

	public virtual void Setup(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 不三万三一丑丁丏丆 丟丅七下丞丝丈丝丟) { }

	public virtual void ShowWindow() { }

	protected virtual void Start() { }

	public void U_BackRequest() { }

	public void U_SpinManyRequest(int 丑丏丟丞且丐丙丒专) { }

	public void U_SpinRequest() { }

	protected virtual void Update() { }

	internal virtual void 丂丅丆下东丌专丂丈(GameEventItem 丗丛万丈丑丕丘丞丕) { }

	private void 万七上丂万一丂丒丞() { }

	protected virtual void 下丛上专丆且丗万丕() { }

	protected void 丌丗丗丄且丅丗丏丕() { }

	[CompilerGenerated]
	internal static void 不丟丏丈东不丂与一(Action 丁丗世下七丒丑丏丒) { }

	internal abstract string 专丐丄丁丘不世丆丆() { }

	protected virtual void 丙不丌丕丘丏东丄丝() { }

	[IteratorStateMachine(typeof(丗丟丅丙丈不上专丅))]
	private IEnumerator 丛丒丘丈丌丅丒丒且() { }

	protected virtual string 丛丙一丁下丗一世三() { }

	[CompilerGenerated]
	internal static void 丞与丙专丕上下丒丞(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丞丕万下丅丘丐一东(丁不一丒丂丗丆东丂 丁丗世下七丒丑丏丒) { }

	protected virtual void 丞世丅丝与万丗且丙() { }

}
