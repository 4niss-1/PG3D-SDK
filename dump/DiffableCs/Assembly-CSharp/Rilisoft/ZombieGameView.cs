namespace Rilisoft;

public class ZombieGameView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丌世丘丟下丟世东不 : IEnumerator<object>, IEnumerator, IDisposable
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
		public 丌世丘丟下丟世东不(int <>1__state) { }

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
	[CompilerGenerated]
	private static ZombieGameView <专丁业三丘丕万丑上>k__BackingField; //Field offset: 0x0
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x20
	private Vector4 丐不丙与丐业一与丆; //Field offset: 0x28
	protected bool 丞丆下东丐丕专丟且; //Field offset: 0x38
	private bool 丒丙丂丙万东丝专丅; //Field offset: 0x39
	[SerializeField]
	private 丅丈丒丆丈不丑世丙 currentPrise; //Field offset: 0x40
	[CompilerGenerated]
	private 丁不一丒丂丗丆东丂 <业丟一三丏丑丆丕丑>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <且丄丕丕下且三下与>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private float <专丝丟丑东丆丗丞丈>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private EventHandler 丏丙世业与与下丐丂; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 丅丄业丅世一且不七; //Field offset: 0x60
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

	internal event EventHandler 丅丄业丅世一且不七
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event EventHandler 丏丙世业与与下丐丂
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 与专与专丒丂丕三不
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal static ZombieGameView 与且业丛丘三三丂一
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	protected 丁不一丒丂丗丆东丂 丏丞丂丈万丗丞丐丈
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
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

	public ZombieGameView() { }

	public void AddReward(GameEventItemData 丂一丈七丈丂且丂丑) { }

	private void Awake() { }

	public 丁不一丒丂丗丆东丂 get_gameEvent() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	public void GetReward() { }

	public void MoveScrollTo(Transform 世丐不世不东万丘丈, bool 东与丁丈上下丑丄不, int 世丞丘丐三丗丏丏与) { }

	public void OnBackColiderClick() { }

	public void OnClose() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public void OnWatch() { }

	public void ShowChest(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁) { }

	protected void 丅丅七丒下东丅业不() { }

	[CompilerGenerated]
	protected float 丅丒丂丒丕丛上七万() { }

	private void 丅业一世不下丅下东() { }

	[CompilerGenerated]
	protected 丁不一丒丂丗丆东丂 万世丗专上三丂丗丐() { }

	[CompilerGenerated]
	internal void 万丞丆丙丆专丟万七(EventHandler 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丈三丌一丏世且丛丘(bool 丁丗世下七丒丑丏丒) { }

	protected void 三丞丁上三丞世三丑() { }

	[CompilerGenerated]
	private static void 上万专业丞丆丄丒业(ZombieGameView 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 不上丆万丑万丑丁丄(EventHandler 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丌世丘丟下丟世东不))]
	private IEnumerator 不丏丞丂上丑丝丈丗(GameObject 丛且丈丕丅上下世不, Vector3 丙丗丞东丕丗丅丈丞, float 丟专七且丂丛丞专丌, int 世丞丘丐三丗丏丏与) { }

	private void 丕丘七丅丌业与丈丏(int 七丒丟丄丐丛丙丂专) { }

	[CompilerGenerated]
	internal void 世专七丟丝下丅丌丒(EventHandler 丁丗世下七丒丑丏丒) { }

	private void 丘不丕丌丂东丞丅一(GameEventScrollView 世丘丂且丄丗一七世) { }

	[CompilerGenerated]
	private void 业丛丄丟七丘丗且上(float 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	protected void 业丛下丈三丟丗丕丆(丁不一丒丂丗丆东丂 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丝丕不丏七万丈丗且(EventHandler 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static ZombieGameView 丞丙丂七世丒丄丄东() { }

}
