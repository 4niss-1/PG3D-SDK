//Type is in global namespace

public sealed class AssetBundlesStateMonitorView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 不丒下与七上丐丑万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AssetBundlesStateMonitorView <>4__this; //Field offset: 0x20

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
		public 不丒下与七上丐丑万(int <>1__state) { }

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

	private enum 丐不丘丕丛专丛一不
	{
		None = 0,
		Downloaded = 1,
		Downloading = 2,
		InQueue = 3,
		Paused = 4,
		ReadyForDownload = 5,
		Unavailable = 6,
	}

	private const string 丒下丏业丂丒丂世丛; //Field offset: 0x0
	private const string 与三丄丐丒上世丄万; //Field offset: 0x0
	private 七丂丕下三丈业丑丌 不丄与七丙业专三丛; //Field offset: 0x50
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
	private 丐不丘丕丛专丛一不 丂七世丏丏七丟东与; //Field offset: 0xD0
	private 七丂丕下三丈业丑丌 丕丒丘与丏一丙丄下; //Field offset: 0xD8
	private UILabel 丈丒业丞丕七丅丁丒; //Field offset: 0xE0
	private string 下下上七不丕丟丆东; //Field offset: 0xE8

	internal 七丂丕下三丈业丑丌 丅上丛丟且丑不丗上
	{
		 get { } //Length: 5
	}

	public AssetBundlesStateMonitorView() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_IncrementPriority() { }

	public void U_ShowBanner() { }

	[IteratorStateMachine(typeof(不丒下与七上丐丑万))]
	private IEnumerator 一丅东丑不东丝丂东() { }

	private void 丁丌丘丙丟七丏下七() { }

	private void 丂丈东下丙丂且世东(long 丒丌丕丞丒丂丂万专, long 丛丗世三丄三不丘专) { }

	private void 丄丅丑丒丝世下丏丌() { }

	internal 七丂丕下三丈业丑丌 丄丈三丝万丌丒专上() { }

	private void 丄不三万三丏丂丈丅() { }

	internal void 丅丞与业世七丂万丂(七丂丕下三丈业丑丌 东丌丗下丞世业一丆) { }

	internal void 丆一专丝丒丗丄世一() { }

	private void 万丁丞三七丈丛丛一() { }

	private void 万丕丅丑丏丛丟丈丒() { }

	private void 万东丐丂与丏东丒业() { }

	private void 丌丁丂丐且业且丟丝() { }

	private void 不丘丛三丗与丗丄且() { }

	internal static string 与丅丏丒丝丆丁丙丈() { }

	private void 与丈丐下丒一丑与业() { }

	private void 丑七世三丁丈丄丟且() { }

	private void 丑丈丆业丒三下不专() { }

	private void 丗一丝丕东丈七丒丟() { }

	private void 丕丆丙丙丒丄丈且丑() { }

	private void 东丂且丞丕丅丂丘下(bool 不丒丝丈丆丘万丝丌) { }

	internal void 东丄丘丕丘万丙丙丝() { }

	internal void 丟七丑业丈丏丝丝丐(string 七丁丛丌且专丝丐丐, long 丒丌丕丞丒丂丂万专, long 丛丗世三丄三不丘专, bool 丏七丏七丁丏丝丅丘) { }

}
