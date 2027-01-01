namespace Rilisoft;

public abstract class AbstractGameEventView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丆丞丂丗丞一丐上七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AbstractGameEventView <>4__this; //Field offset: 0x20
		public GameObject obj; //Field offset: 0x28
		public int fakeSpinsCount; //Field offset: 0x30
		public Vector3 localOffset; //Field offset: 0x34
		private UIPanel <panel>5__2; //Field offset: 0x40
		private float <scrollTime>5__3; //Field offset: 0x48
		private float <timeElapsed>5__4; //Field offset: 0x4C
		private Vector3 <startPanelPosition>5__5; //Field offset: 0x50
		private Vector3 <endPanelPosition>5__6; //Field offset: 0x5C
		private Vector2 <startOffset>5__7; //Field offset: 0x68
		private Vector2 <endOffset>5__8; //Field offset: 0x70
		private float <acceleration>5__9; //Field offset: 0x78
		private int <prevElapsedItems>5__10; //Field offset: 0x7C
		private float <oneMoveTime>5__11; //Field offset: 0x80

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
		public 丆丞丂丗丞一丐上七(int <>1__state) { }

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
	private sealed class 丈丗东专丟不丐一丝
	{
		public DroppedItemData lastDroppedItem; //Field offset: 0x10

		public 丈丗东专丟不丐一丝() { }

		internal bool 丝上东不丗丟业丘丌(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丌三丅丂丝东丑一丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AbstractGameEventView <>4__this; //Field offset: 0x20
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
		public 丌三丅丂丝东丑一丂(int <>1__state) { }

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

	protected const string 丏丑丒与丏丙与丕世; //Field offset: 0x0
	protected const string 万丑专上丟丘业丏丛; //Field offset: 0x0
	protected const string 七丒不丈丄丑丄上丁; //Field offset: 0x0
	internal static bool 上丄丙丏丝丐丗丝丈; //Field offset: 0x0
	internal static Action<GameEventItem> 丌丕一丄丂丛七万丝; //Field offset: 0x8
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x20
	private Vector4 丐不丙与丐业一与丆; //Field offset: 0x28
	protected bool 丞丆下东丐丕专丟且; //Field offset: 0x38
	[CompilerGenerated]
	private 丁不一丒丂丗丆东丂 <业丟一三丏丑丆丕丑>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <且丄丕丕下且三下与>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <专丝丟丑东丆丗丞丈>k__BackingField; //Field offset: 0x4C
	private bool 丛丄七七不且专丕不; //Field offset: 0x50
	[SerializeField]
	protected UILabel _endTimerLabel; //Field offset: 0x58
	[SerializeField]
	protected GameObject _progressIndicator; //Field offset: 0x60
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x68
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x70
	[SerializeField]
	protected GameObject _backButton; //Field offset: 0x78
	[SerializeField]
	protected GameObject _infoButton; //Field offset: 0x80
	[SerializeField]
	protected GameObject _bankButtonHolder; //Field offset: 0x88
	[SerializeField]
	protected GameEventProgressBar _progressBar; //Field offset: 0x90
	[SerializeField]
	protected float _waitAfterSpin; //Field offset: 0x98
	[Header("sound settings")]
	[SerializeField]
	protected AudioClip _openClip; //Field offset: 0xA0
	[SerializeField]
	protected AudioClip _closeClip; //Field offset: 0xA8
	[SerializeField]
	protected AudioClip _spinClip; //Field offset: 0xB0
	[SerializeField]
	private float spinClipPlayDelay; //Field offset: 0xB8
	[SerializeField]
	protected AudioClip _changeChestClip; //Field offset: 0xC0
	[SerializeField]
	protected AudioClip _chestOpenClip; //Field offset: 0xC8
	[SerializeField]
	protected AudioClip _chestCloseClip; //Field offset: 0xD0
	[SerializeField]
	private AnimationCurve _stopCurve; //Field offset: 0xD8

	public abstract bool 七且上丂丁业下东丆
	{
		 get { } //Length: 0
		protected set { } //Length: 0
	}

	public bool 与专与专丒丂丕三不
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected 丁不一丒丂丗丆东丂 丏丞丂丈万丗丞丐丈
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public abstract bool 世丆丑丈不丝三业丙
	{
		 get { } //Length: 0
		protected set { } //Length: 0
	}

	public 丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东
	{
		 get { } //Length: 5
	}

	protected float 丟三丘与丁丈万世东
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	private static AbstractGameEventView() { }

	protected AbstractGameEventView() { }

	public abstract void CloseChests(Action 丝丌东与万丑与丗丛, bool 丄丑丝丙且东一丙丌 = false) { }

	public abstract bool get_AnyAnimationsPlaying() { }

	public 丁不一丒丂丗丆东丂 get_gameEvent() { }

	public abstract bool get_SpinActive() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	public void MoveScrollTo(Transform 世丐不世不东万丘丈, bool 东与丁丈上下丑丄不, int 世丞丘丐三丗丏丏与) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public abstract void Show(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, bool 丁丞丑丈东丅业丐七 = false) { }

	public virtual void ShowChest(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁) { }

	public abstract void Shutdown() { }

	public abstract void SpinTo(int 万且万丙丛丂丘丗不, List<GameEventItemData> 丐丗丄丑与专丛丙一) { }

	public virtual void UpdateProgressBar() { }

	protected abstract void 一丑不万丂丟东丟丕(bool 丁丗世下七丒丑丏丒) { }

	protected virtual void 丅丅七丒下东丅业不() { }

	[CompilerGenerated]
	protected float 丅丒丂丒丕丛上七万() { }

	[CompilerGenerated]
	protected 丁不一丒丂丗丆东丂 万世丗专上三丂丗丐() { }

	[CompilerGenerated]
	private void 丈三丌一丏世且丛丘(bool 丁丗世下七丒丑丏丒) { }

	protected void 三丞丁上三丞世三丑(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁) { }

	protected abstract void 不丏丌丌丒且下万上(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丆丞丂丗丞一丐上七))]
	private IEnumerator 不丏丞丂上丑丝丈丗(GameObject 丛且丈丕丅上下世不, Vector3 丙丗丞东丕丗丅丈丞, float 丟专七且丂丛丞专丌, int 世丞丘丐三丗丏丏与) { }

	protected bool 与丈且东丅专与丝丙() { }

	[CompilerGenerated]
	private void 丗丅一专与世丟三上() { }

	private void 丕丘七丅丌业与丈丏(int 七丒丟丄丐丛丙丂专) { }

	private void 丘不丕丌丂东丞丅一(GameEventScrollContainerView 世丘丂且丄丗一七世) { }

	internal Action 业上万丘三丘丈与七(bool 下上丞丐专三丁三丕) { }

	[CompilerGenerated]
	private void 业丛丄丟七丘丗且上(float 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	protected void 业丛下丈三丟丗丕丆(丁不一丒丂丗丆东丂 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丌三丅丂丝东丑一丂))]
	protected virtual IEnumerator 丛丒丘丈丌丅丒丒且() { }

}
