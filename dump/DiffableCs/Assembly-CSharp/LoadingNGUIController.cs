//Type is in global namespace

public sealed class LoadingNGUIController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<LoadingTipsView> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 七不不丒丄丒与丂专(LoadingTipsView ltv) { }

	}

	[CompilerGenerated]
	private sealed class 丏丘世一东丄且丌丟
	{
		public LoadingNGUIController <>4__this; //Field offset: 0x10
		public 一且下丅丙丂一丒丕 mapEvent; //Field offset: 0x18
		public 丕一丙三丝丂丙且专 tag; //Field offset: 0x20

		public 丏丘世一东丄且丌丟() { }

		internal void 丗上丐上丒丗一丞七(LoadingTipsView ltv) { }

	}

	internal enum 东丈丕业东世业世七 : int
	{
		none = 0,
		simpleTips = 1,
		bpChallenge = 2,
		pixelPassTask = 3,
		clanWarV2Task = 4,
	}

	[CompilerGenerated]
	private sealed class 丞丗世丏且丈丌世丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LoadingNGUIController <>4__this; //Field offset: 0x20
		public Action<LoadingTipsView> show; //Field offset: 0x28
		private IEnumerator<丘万世丅丂且万丐丅> <load>5__2; //Field offset: 0x30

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
		public 丞丗世丏且丈丌世丘(int <>1__state) { }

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

	private static bool 丁业丈丟下且与与丗; //Field offset: 0x0
	private const string 且且万世丞与上丝与; //Field offset: 0x0
	private static readonly string 七丘东丙东一丛专丆; //Field offset: 0x8
	private static bool 丗万上丟丛万三丒丕; //Field offset: 0x10
	internal static bool 丏丌不丑万业且丟三; //Field offset: 0x11
	private string 丄丄丌丌丆与丟丆下; //Field offset: 0x20
	public UITexture loadingNGUITexture; //Field offset: 0x28
	public UITexture quitNGUITexture; //Field offset: 0x30
	public UILabel[] levelNameLabels; //Field offset: 0x38
	public UILabel[] levelSettingLabels; //Field offset: 0x40
	public UILabel recommendedForThisMap; //Field offset: 0x48
	public Transform gunsPoint; //Field offset: 0x50
	public Transform UIRoot; //Field offset: 0x58

	internal static bool 丄专业丝丂丘专不世
	{
		internal get { } //Length: 126
		internal set { } //Length: 83
	}

	public bool 万丁丕丈丏一不业丝
	{
		 get { } //Length: 137
		 set { } //Length: 153
	}

	internal static bool 专丞丗与万丈丒丒丗
	{
		internal get { } //Length: 79
		internal set { } //Length: 84
	}

	public string 业七丌专丆与丕丞且
	{
		 set { } //Length: 13
	}

	public float 东万丌丌下丐东丆上
	{
		 get { } //Length: 141
		 set { } //Length: 145
	}

	private static LoadingNGUIController() { }

	public LoadingNGUIController() { }

	public bool get_IsShowingTip() { }

	public float get_ShowingTime() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_IsShowingTip(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_SceneToLoad(string 丒丂丐丘丂三丅丐丕) { }

	public void set_ShowingTime(float 丒丂丐丘丂三丅丐丕) { }

	public void SetEnabledGunsScroll(bool 丂丟丞丑与丁丘丟一) { }

	public void SetEnabledMapName(bool 丂丟丞丑与丁丘丟一) { }

	public void SetLoadingTexture(Texture 三不世丛丟丄丘专丙) { }

	public void SetQuitTexture(Texture 三不世丛丟丄丘专丙) { }

	internal static void 丂丒三上上丕丁丕丄(bool 丒丂丐丘丂三丅丐丕) { }

	private void 七丌且丁丑世专不丐(LoadingTipsView 丑且业丁丁下与业七, 一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞, 丕一丙三丝丂丙且专 丘丝丛丌丌七丏东丗) { }

	internal void 丄丁一丒一丅业丝丒(bool 上丆三丂世丒丂三丗 = false, 一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞 = null) { }

	internal static bool 下世丗万不下丄丞丂() { }

	internal static bool 丌万丒一七东丂与专() { }

	private LoadingTipsView 丏东七丟丝一丞丅丛(GameObject 丆丅丐丌丄世丁丟且) { }

	internal static void 丕丏与七丟丒丙丂丝(bool 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丞丗世丏且丈丌世丘))]
	private IEnumerator 丝丞丘丅世专丐丌一(Action<LoadingTipsView> 丟丕丝丏丏丞一世七) { }

	private void 丞丆丗丐不上丝一三(Action<LoadingTipsView> 丟丕丝丏丏丞一世七) { }

	internal static bool 丞且丁丏丈与东丞上(Transform 丘与与丌丕一丙丂且) { }

}
