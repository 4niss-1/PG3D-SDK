namespace Rilisoft;

public class ZombieGameView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丙丝不丒丕丞丛丌丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ZombieGameView <>4__this; //Field offset: 0x20
		public GameObject obj; //Field offset: 0x28
		public int fakeSpinsCount; //Field offset: 0x30
		public Vector3 localOffset; //Field offset: 0x34
		private UIPanel <panel>5__2; //Field offset: 0x40
		private float <scrollTime>5__3; //Field offset: 0x48
		private float <timeElapsed>5__4; //Field offset: 0x4C
		private Transform <panelTransform>5__5; //Field offset: 0x50
		private Vector3 <startPanelPosition>5__6; //Field offset: 0x58
		private Vector3 <endPanelPosition>5__7; //Field offset: 0x64
		private Vector2 <startOffset>5__8; //Field offset: 0x70
		private Vector2 <endOffset>5__9; //Field offset: 0x78
		private float <acceleration>5__10; //Field offset: 0x80
		private int <prevElapsedItems>5__11; //Field offset: 0x84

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
		public 丙丝不丒丕丞丛丌丕(int <>1__state) { }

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
	[CompilerGenerated]
	private static ZombieGameView <丘丌丁专丏丗丛丐丁>k__BackingField; //Field offset: 0x0
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x20
	private Vector4 三丁丛丌东丛且丈丐; //Field offset: 0x28
	protected bool 世七世丏丁丞丌丟丌; //Field offset: 0x38
	private bool 丆丆业丒与丂丐丞丒; //Field offset: 0x39
	[SerializeField]
	private 丅丅丙丝丂下丕世丄 currentPrise; //Field offset: 0x40
	[CompilerGenerated]
	private 业丕丆三丁丏丒且丒 <丒丏丝丝丅丝与且业>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <一丑世丛丘丑丙丗业>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private float <丕丁丆世丘丗丄丕丟>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private EventHandler 专丄丒丂丆专丞丑丐; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 丗丏丝丅七丙上丕一; //Field offset: 0x60
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x68
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x70
	[SerializeField]
	protected GameObject _backButton; //Field offset: 0x78
	[SerializeField]
	protected float _waitAfterSpin; //Field offset: 0x80
	[SerializeField]
	protected GiftHUDItem giftRewardView; //Field offset: 0x88
	[Header("sound settings")]
	[SerializeField]
	protected AudioClip _openClip; //Field offset: 0x90
	[SerializeField]
	protected AudioClip _closeClip; //Field offset: 0x98
	[SerializeField]
	protected AudioClip _spinClip; //Field offset: 0xA0
	[SerializeField]
	private float spinClipPlayDelay; //Field offset: 0xA8
	[SerializeField]
	protected AudioClip _changeChestClip; //Field offset: 0xB0
	[SerializeField]
	protected AudioClip _chestOpenClip; //Field offset: 0xB8
	[SerializeField]
	protected AudioClip _chestCloseClip; //Field offset: 0xC0
	[SerializeField]
	private AnimationCurve _stopCurve; //Field offset: 0xC8
	[SerializeField]
	private GameEventRewardView RewardView; //Field offset: 0xD0

	internal event EventHandler 专丄丒丂丆专丞丑丐
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event EventHandler 丗丏丝丅七丙上丕一
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	protected private float 丂三丗且丅七丂丕不
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	internal static ZombieGameView 丑丅万丒丑丂丂丗丏
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public 业丕丆三丁丏丒且丒 丒丐一世丁不与专万
	{
		 get { } //Length: 5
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

	public ZombieGameView() { }

	public void AddReward(GameEventItemData 丂丛且丒且丈上不东) { }

	private void Awake() { }

	public 业丕丆三丁丏丒且丒 get_gameEvent() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	public void GetReward() { }

	public void MoveScrollTo(Transform 丗丛与丝丂丟业上丗, bool 丆丂专丈丂丗丗丘丂, int 与丒丟丅一上世下丙) { }

	public void OnBackColiderClick() { }

	public void OnClose() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public void OnWatch() { }

	public void ShowChest(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万) { }

	[IteratorStateMachine(typeof(丙丝不丒丕丞丛丌丕))]
	private IEnumerator 丁丂七且专丁上丕三(GameObject 丅丆丏丄七丂丑世七, Vector3 三丘业东丛丗上丏丏, float 业丙丕丒丈东万丙丘, int 与丒丟丅一上世下丙) { }

	[CompilerGenerated]
	protected float 丁七不丆丒丐丟万丂() { }

	private void 丂丘一东专七丆丝丑() { }

	[CompilerGenerated]
	private void 七丁与丄丛丛东丝业(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丅丗七上丌丑丛世丛(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private static void 丅丗丄不丐丑丑三丛(ZombieGameView 丒丂丐丘丂三丅丐丕) { }

	protected void 万丘七丅丛七丕丝丗() { }

	[CompilerGenerated]
	protected void 丈丏丁丂丞丗丆丙丂(业丕丆三丁丏丒且丒 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 三不丈丆丈丁丆丑丑(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static ZombieGameView 不丕丘丞丞丂下丗且() { }

	protected void 与不上丐与丐丛丑丅() { }

	private void 丐下丞且丌丗七丏丏(GameEventScrollView 世上丑丅丛七丏七丂) { }

	private void 丑世与丒丞丗丕不三(int 与且丄丁下丂丒丕万) { }

	[CompilerGenerated]
	internal void 丒丁三丈万世丛丏不(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	protected 业丕丆三丁丏丒且丒 丗与丆丛东丑与丛丒() { }

	[CompilerGenerated]
	internal void 且丅下东丞丂不一三(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丞三丄丙丐丛丝丒且(EventHandler 丒丂丐丘丂三丅丐丕) { }

}
