//Type is in global namespace

public sealed class AssetBundlesStateMonitorView : PGBehaviour
{
	private enum 丌丏丙丝上丞丘丕丑 : int
	{
		None = 0,
		Downloaded = 1,
		Downloading = 2,
		InQueue = 3,
		Paused = 4,
		ReadyForDownload = 5,
		Unavailable = 6,
	}

	[CompilerGenerated]
	private sealed class 丙丏且丈丄丐丐丕丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AssetBundlesStateMonitorView <>4__this; //Field offset: 0x20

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
		public 丙丏且丈丄丐丐丕丟(int <>1__state) { }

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

	private const string 丁且专丘一与不丈丞; //Field offset: 0x0
	private const string 丁丅东丂丕丆与丂丕; //Field offset: 0x0
	private 丗丑丆东丑世不丆丛 丈七丌与丟三丙丞丗; //Field offset: 0x50
	[SerializeField]
	private List<UILabel> nameLabel; //Field offset: 0x58
	[SerializeField]
	private List<UILabel> downloadedSizeLabel; //Field offset: 0x60
	[SerializeField]
	private List<UILabel> percentLabel; //Field offset: 0x68
	[SerializeField]
	private List<UISprite> progressBar; //Field offset: 0x70
	[SerializeField]
	private GameObject statesHolder; //Field offset: 0x78
	[SerializeField]
	private GameObject stateReadyForDownload; //Field offset: 0x80
	[SerializeField]
	private GameObject stateFinished; //Field offset: 0x88
	[SerializeField]
	private GameObject stateDownloading; //Field offset: 0x90
	[SerializeField]
	private GameObject statePaused; //Field offset: 0x98
	[SerializeField]
	private GameObject stateInQueue; //Field offset: 0xA0
	[SerializeField]
	private Color downloadedMbColor; //Field offset: 0xA8
	[SerializeField]
	private Color totalMbColor; //Field offset: 0xB8
	[SerializeField]
	private List<GameObject> labelsAboveButton; //Field offset: 0xC8
	private 丌丏丙丝上丞丘丕丑 上下丙万丏丗上上与; //Field offset: 0xD0
	private 丗丑丆东丑世不丆丛 专上与丘丏丄一丅丕; //Field offset: 0xD8
	private UILabel 一丈丅丂丏业丁东下; //Field offset: 0xE0
	private string 丛上丘丛且与丑丙丝; //Field offset: 0xE8

	internal 丗丑丆东丑世不丆丛 丏丁丙丌丈万与丝一
	{
		internal get { } //Length: 5
	}

	public AssetBundlesStateMonitorView() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_IncrementPriority() { }

	public void U_ShowBanner() { }

	[IteratorStateMachine(typeof(丙丏且丈丄丐丐丕丟))]
	private IEnumerator 丁三专万业一丈丛丅() { }

	internal 丗丑丆东丑世不丆丛 丅一不丝下丌丕丒丌() { }

	private void 丅丏丟世下且世丒一() { }

	internal void 丆丅东丆丁业业丕丄(string 东丟七七丛丞且专丕, long 丗丐上业丗丙丝三丅, long 丅专丌丄丝丞不丂上, bool 丙丏下一万丙万丆万) { }

	private void 丆丛丙丈业丘东专三() { }

	private void 万丈丘丛丕丞与专丘() { }

	internal void 下与上丐丂丘且丂丕() { }

	private void 与丁下且万专七专丅() { }

	private void 与丐上丞丏丈三丈业() { }

	private void 丒丈丈丑丆万丂丆丞() { }

	private void 丒丕下一丁丞丌丛丑() { }

	internal void 丒丝专下专丐丛丛专() { }

	private void 专与三丗三丒丛丆上(bool 丐下丕万丘专东丌丟) { }

	private void 且不丕且丌丏丐一业() { }

	private void 丘丂丏与世丕丗丛丒() { }

	internal void 丘丅业丅不丑丟丗丟(丗丑丆东丑世不丆丛 丅丄丕专丅丒丙丐业) { }

	private void 丘丆不丂丐丆丑丘丁(long 丗丐上业丗丙丝三丅, long 丅专丌丄丝丞不丂上) { }

	internal static string 业万三丞业三丗丗丂() { }

	private void 东专万三丕不丘专丏() { }

	private void 东丟丗丙东专丛丁丆() { }

	private void 丝丂一丗上丑丝与万() { }

	private void 丞世丏丂丝丞丄七丂() { }

}
