//Type is in global namespace

internal sealed class ProgressRoadPointInfoView : PGBehaviour
{
	internal class ScaleSettings
	{
		public int itemsCount; //Field offset: 0x10
		public float scale; //Field offset: 0x14
		public float position; //Field offset: 0x18

		public ScaleSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丟丟世业丛丄丒与丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public List<丒丞丏丆下七丘万业> pointsData; //Field offset: 0x20
		public ProgressRoadPointInfoView <>4__this; //Field offset: 0x28
		public bool showRewards; //Field offset: 0x30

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
		public 丟丟世业丛丄丒与丏(int <>1__state) { }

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
	private static Action 上丈丑丅丆丛丂三丒; //Field offset: 0x0
	[SerializeField]
	private UILabel headerLabel; //Field offset: 0x50
	[SerializeField]
	private ProgressRoadPointNewItemsView itemsView; //Field offset: 0x58
	[SerializeField]
	private ProgressRoadPointNewContentView contentView; //Field offset: 0x60
	[SerializeField]
	private ProgressRoadPointRewardsView rewardsView; //Field offset: 0x68
	[SerializeField]
	private WidgetLayout contentViewsLayout; //Field offset: 0x70
	[SerializeField]
	private ScrollViewHelper weaponsScroll; //Field offset: 0x78
	[SerializeField]
	private List<ScrollViewHelper> scrollHelpers; //Field offset: 0x80
	[SerializeField]
	private string lockedHeaderKey; //Field offset: 0x88
	[SerializeField]
	private string unlockedHeaderKey; //Field offset: 0x90
	[SerializeField]
	private float stepDelay; //Field offset: 0x98
	[SerializeField]
	private List<ScaleSettings> scaleSettings; //Field offset: 0xA0
	[SerializeField]
	private List<ScaleSettings> scaleSettingsModes; //Field offset: 0xA8
	private IDisposable 东下丁丞万丁丒七一; //Field offset: 0xB0
	private Coroutine 丅三丁丈七且丁丘万; //Field offset: 0xB8

	internal static event Action 上丈丑丅丆丛丂三丒
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public ProgressRoadPointInfoView() { }

	public void Hide() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Show(丒丞丏丆下七丘万业 丟业与丈丂万七且丌, bool 丅丐丐丌丐丄丂专丑) { }

	public void Show(List<丒丞丏丆下七丘万业> 丁东丆丄下业丐丏不, bool 丅丐丐丌丐丄丂专丑) { }

	[CompilerGenerated]
	internal static void 丅丈专世丕丄丟世不(Action 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丟丟世业丛丄丒与丏))]
	private IEnumerator 上丘丝三上丆七与一(List<丒丞丏丆下七丘万业> 丁东丆丄下业丐丏不, bool 丅丐丐丌丐丄丂专丑) { }

	private void 丕东丅丈丄与丘丙专(List<ScaleSettings> 万丌业丐七丟丐七七, Transform 下下七丕且丐丑专丒, int 丘丙丝与专丆东丞丘) { }

	[CompilerGenerated]
	internal static void 丙丏一世丙丑丗下丝(Action 丁丗世下七丒丑丏丒) { }

}
