//Type is in global namespace

internal sealed class ProgressRoadPointInfoView : PGBehaviour
{
	public class ScaleSettings
	{
		public int itemsCount; //Field offset: 0x10
		public float scale; //Field offset: 0x14
		public float position; //Field offset: 0x18

		public ScaleSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丆丑专丅东丆丝丌丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public List<丅丑丞与丁下丑丝丞> pointsData; //Field offset: 0x20
		public ProgressRoadPointInfoView <>4__this; //Field offset: 0x28
		public bool showRewards; //Field offset: 0x30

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
		public 丆丑专丅东丆丝丌丘(int <>1__state) { }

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
	private static Action 丐丞一丝世上丟世丟; //Field offset: 0x0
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
	private IDisposable 不丟上下丄丛丝专丆; //Field offset: 0xB0
	private Coroutine 丌丟东丒丆丂丌丝且; //Field offset: 0xB8

	internal static event Action 丐丞一丝世上丟世丟
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	public ProgressRoadPointInfoView() { }

	public void Hide() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Show(丅丑丞与丁下丑丝丞 上丅丞世丁丒丕丆丒, bool 且丕一七东东丙且丕) { }

	public void Show(List<丅丑丞与丁下丑丝丞> 丏丑业丆世丑丘丁丆, bool 且丕一七东东丙且丕) { }

	[IteratorStateMachine(typeof(丆丑专丅东丆丝丌丘))]
	private IEnumerator 上一丗丏丈世丙丕丒(List<丅丑丞与丁下丑丝丞> 丏丑业丆世丑丘丁丆, bool 且丕一七东东丙且丕) { }

	[CompilerGenerated]
	internal static void 下丂丙丏丟丒东世不(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 不丘丅丑东丟丂专丌(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丏与丘三丑丑丑且丝(List<ScaleSettings> 丞丕下丌丅丅丘丟丈, Transform 万丙丌不丆与丘七三, int 世丟下丝万丆丂且与) { }

}
