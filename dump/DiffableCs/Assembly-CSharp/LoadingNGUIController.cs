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

		internal void 丐丐丟丘丆丄丈丄下(LoadingTipsView ltv) { }

	}

	[CompilerGenerated]
	private sealed class 丄一丄丆丁丏丌下丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LoadingNGUIController <>4__this; //Field offset: 0x20
		public Action<LoadingTipsView> show; //Field offset: 0x28
		private IEnumerator<七丒下丕丟丌下丗不> <load>5__2; //Field offset: 0x30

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
		public 丄一丄丆丁丏丌下丆(int <>1__state) { }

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
	private sealed class 丅不丄丅丌丈丞丌东
	{
		public LoadingNGUIController <>4__this; //Field offset: 0x10
		public 上丐东丑三上丞一丐 mapEvent; //Field offset: 0x18
		public 丏丂丕七与丐万专丒 tag; //Field offset: 0x20

		public 丅不丄丅丌丈丞丌东() { }

		internal void 丅丂不丑丙丞三丁不(LoadingTipsView ltv) { }

	}

	public enum 丒丁丗丘丂专丑上丏
	{
		none = 0,
		simpleTips = 1,
		bpChallenge = 2,
		pixelPassTask = 3,
		clanWarV2Task = 4,
	}

	private static bool 东丛丗丑与丐丕丕与; //Field offset: 0x0
	private const string 丘丄上丌丕丄丂东丗; //Field offset: 0x0
	private static readonly string 且万丗丅丙与一丝丝; //Field offset: 0x8
	private static bool 丞丄丟丙且东丙丙丛; //Field offset: 0x10
	internal static bool 世万上丅上丒三业不; //Field offset: 0x11
	private string 且业专丝丟丟丏下东; //Field offset: 0x20
	public UITexture loadingNGUITexture; //Field offset: 0x28
	public UITexture quitNGUITexture; //Field offset: 0x30
	public UILabel[] levelNameLabels; //Field offset: 0x38
	public UILabel[] levelSettingLabels; //Field offset: 0x40
	public UILabel recommendedForThisMap; //Field offset: 0x48
	public Transform gunsPoint; //Field offset: 0x50
	public Transform UIRoot; //Field offset: 0x58

	internal static bool 丆丁丕丁七丕上与万
	{
		 get { } //Length: 79
		 set { } //Length: 84
	}

	internal static bool 丆丅丛业三东且丙丗
	{
		 get { } //Length: 126
		 set { } //Length: 83
	}

	public string 丞世与丗丅七丐丏丏
	{
		 set { } //Length: 13
	}

	public bool 丟丅东丛丛丌一丕丛
	{
		 get { } //Length: 137
		 set { } //Length: 153
	}

	public float 丟三丏丙丂专丛业丒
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

	public void set_IsShowingTip(bool 丁丗世下七丒丑丏丒) { }

	public void set_SceneToLoad(string 丁丗世下七丒丑丏丒) { }

	public void set_ShowingTime(float 丁丗世下七丒丑丏丒) { }

	public void SetEnabledGunsScroll(bool 丆丆下丙世下且与三) { }

	public void SetEnabledMapName(bool 丆丆下丙世下且与三) { }

	public void SetLoadingTexture(Texture 丁丘丛丘万东丝丙丏) { }

	public void SetQuitTexture(Texture 丁丘丛丘万东丝丙丏) { }

	internal void 七万丒丈与丗丅不上(bool 丆七万上丙丙万下丁 = false, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞 = null) { }

	internal static bool 丌丙丛专丌三且一且(Transform 丐业业丝丈不丛丘丏) { }

	internal static void 丐丙上与丁且不专东(bool 丁丗世下七丒丑丏丒) { }

	private void 丒丈丑丄丘三一丗丅(Action<LoadingTipsView> 丐丏下下万世与丕世) { }

	private void 丒且丌七丒丑丟丑丞(LoadingTipsView 丟七丑丟七下丒上丑, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞, 丏丂丕七与丐万专丒 且丕丝丘世丈三世且) { }

	internal static bool 丗丐丒下丝专丁丝丗() { }

	internal static bool 世丙上丁万且业下丝() { }

	private LoadingTipsView 业丒丒丕丙专七一丐(GameObject 丒业丕七三一世三一) { }

	[IteratorStateMachine(typeof(丄一丄丆丁丏丌下丆))]
	private IEnumerator 丞丑东丟万丂世丘万(Action<LoadingTipsView> 丐丏下下万世与丕世) { }

	internal static void 丟丟丂世丏专丁丑业(bool 丁丗世下七丒丑丏丒) { }

}
