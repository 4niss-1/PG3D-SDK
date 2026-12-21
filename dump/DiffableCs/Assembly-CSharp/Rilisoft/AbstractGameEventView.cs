namespace Rilisoft;

public abstract class AbstractGameEventView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 下七万下丟丅丞丘丂
	{
		public DroppedItemData lastDroppedItem; //Field offset: 0x10

		public 下七万下丟丅丞丘丂() { }

		internal bool 七不丌丞丙三丏且丛(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丑丞丒丕专专下上丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丞丒丕专专下上丑(int <>1__state) { }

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
	private sealed class 丕丌下世不万丁且丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AbstractGameEventView <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 丕丌下世不万丁且丟(int <>1__state) { }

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

	protected const string 丆与七不丏下丈世丈; //Field offset: 0x0
	protected const string 丗三丞丂丒丛三万与; //Field offset: 0x0
	protected const string 上上三世世七丈丒丟; //Field offset: 0x0
	internal static bool 业丄丏丕丟丑丏业世; //Field offset: 0x0
	internal static Action<GameEventItem> 丞丂丝丞下万不丈丞; //Field offset: 0x8
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x20
	private Vector4 三丁丛丌东丛且丈丐; //Field offset: 0x28
	protected bool 世七世丏丁丞丌丟丌; //Field offset: 0x38
	[CompilerGenerated]
	private 业丕丆三丁丏丒且丒 <丒丏丝丝丅丝与且业>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <一丑世丛丘丑丙丗业>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <丕丁丆世丘丗丄丕丟>k__BackingField; //Field offset: 0x4C
	private bool 丛丘丏东万业不且丙; //Field offset: 0x50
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

	public abstract bool 丂三丈世丏丗七丈丙
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected private float 丂三丗且丅七丂丕不
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public 业丕丆三丁丏丒且丒 丒丐一世丁不与专万
	{
		 get { } //Length: 5
	}

	public abstract bool 专一万三万上一不丕
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected 业丕丆三丁丏丒且丒 丗丅丟世上丐丂上丝
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private bool 丗三丏万丒丞丑丟七
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static AbstractGameEventView() { }

	protected AbstractGameEventView() { }

	public abstract void CloseChests(Action 丌丌丈丗丑丅业丈丆, bool 丗丕丒丗不丏丛七丐 = false) { }

	public abstract bool get_AnyAnimationsPlaying() { }

	public 业丕丆三丁丏丒且丒 get_gameEvent() { }

	public abstract bool get_SpinActive() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	public void MoveScrollTo(Transform 丗丛与丝丂丟业上丗, bool 丆丂专丈丂丗丗丘丂, int 与丒丟丅一上世下丙) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public abstract void Show(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, bool 丗七丄丑丙丐丅丝丅 = false) { }

	public override void ShowChest(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万) { }

	public abstract void Shutdown() { }

	public abstract void SpinTo(int 丟且丕丕专业丛丝丙, List<GameEventItemData> 丒丈东专丙丒上且万) { }

	public override void UpdateProgressBar() { }

	internal Action 一业与专与丁下丁丈(bool 且专丆丑与丂丟不与) { }

	[IteratorStateMachine(typeof(丑丞丒丕专专下上丑))]
	private IEnumerator 丁丂七且专丁上丕三(GameObject 丅丆丏丄七丂丑世七, Vector3 三丘业东丛丗上丏丏, float 业丙丕丒丈东万丙丘, int 与丒丟丅一上世下丙) { }

	[CompilerGenerated]
	protected float 丁七不丆丒丐丟万丂() { }

	[CompilerGenerated]
	private void 七丁与丄丛丛东丝业(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丅丗七上丌丑丛世丛(bool 丒丂丐丘丂三丅丐丕) { }

	protected void 万丘七丅丛七丕丝丗(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万) { }

	[CompilerGenerated]
	protected void 丈丏丁丂丞丗丆丙丂(业丕丆三丁丏丒且丒 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 上不丞丞不丛世丙丅() { }

	protected override void 与不上丐与丐丛丑丅() { }

	protected abstract void 丏丈丅丘丕下东丒与(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丐下丞且丌丗七丏丏(GameEventScrollContainerView 世上丑丅丛七丏七丂) { }

	private void 丑世与丒丞丗丕不三(int 与且丄丁下丂丒丕万) { }

	protected bool 专业万东一业与丐丕() { }

	[CompilerGenerated]
	protected 业丕丆三丁丏丒且丒 丗与丆丛东丑与丛丒() { }

	protected abstract void 世丞丌与丒东丐七丛(bool 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丕丌下世不万丁且丟))]
	protected override IEnumerator 业丆一丞丞不丌丈上() { }

}
