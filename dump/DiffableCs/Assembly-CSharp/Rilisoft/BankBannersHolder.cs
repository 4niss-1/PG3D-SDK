namespace Rilisoft;

internal class BankBannersHolder : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丟丐丐东丄丅丑不上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BannerWindowType windowType; //Field offset: 0x20
		public GameObject banner; //Field offset: 0x28
		public BankBannersHolder <>4__this; //Field offset: 0x30
		public int generation; //Field offset: 0x38
		public Action onFailed; //Field offset: 0x40
		public List<String> contentPaths; //Field offset: 0x48
		public Func<BannerWindow, Boolean> beforeOpenBanner; //Field offset: 0x50
		public 丒且丅丗与东丏且丁 bannerParams; //Field offset: 0x58
		public int panelsDepthIncrement; //Field offset: 0x188
		public Action<BannerWindow> onOpened; //Field offset: 0x190
		private string <bannerPath>5__2; //Field offset: 0x198
		private 丌不万专且丆丌丂业 <deadline>5__3; //Field offset: 0x1A0
		private 丘万世丅丂且万丐丅 <result>5__4; //Field offset: 0x1A8
		private IEnumerator<丘万世丅丂且万丐丅> <request>5__5; //Field offset: 0x1B0
		private int <i>5__6; //Field offset: 0x1B8
		private 丘万世丅丂且万丐丅 <contentResult>5__7; //Field offset: 0x1C0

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
		public 丟丐丐东丄丅丑不上(int <>1__state) { }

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

	private const float 丘丞丌丛上丞丞上业; //Field offset: 0x0
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x20
	[SerializeField]
	private bool _needHideByOnApplicationPause; //Field offset: 0x28
	[SerializeField]
	private Transform content; //Field offset: 0x30
	private GameObject 丈三七业丙丞丈丕丛; //Field offset: 0x38
	public BankBannersHolderInfluencer influencer; //Field offset: 0x40
	private readonly Dictionary<BannerWindowType, GameObject> 下上丏丐丞丕丑丘丅; //Field offset: 0x48
	private readonly Dictionary<BannerWindowType, GameObject> 东丂上丘万丏丆一丄; //Field offset: 0x50
	private int 丂世丆下丆丟世丟与; //Field offset: 0x58
	private int 三丝丌业丒且丐丂丗; //Field offset: 0x5C
	private int 丂丈与丂丙不丂丕七; //Field offset: 0x60
	private bool 与丌丞上丅丕与丐丑; //Field offset: 0x64

	public GameObject 下七一丕丙丑上丏丝
	{
		 get { } //Length: 5
	}

	internal bool 丌丂丗丞丏一一专不
	{
		internal get { } //Length: 5
		internal set { } //Length: 4
	}

	internal bool 东不三丗七不丘一丁
	{
		internal get { } //Length: 80
	}

	internal bool 丟且丞丘丈丝一东丕
	{
		internal get { } //Length: 15
	}

	public BankBannersHolder() { }

	public void ClearBackSubscription() { }

	public GameObject get_CurrentBanner() { }

	private void OnApplicationPause(bool 七丟丄一三丆与丏不) { }

	private void OnDisable() { }

	internal void Reset() { }

	public void ShowBanner(BannerWindowType 丆丝丂万万万丕下丐, Func<BannerWindow, Boolean> 丑东万丑不丈与丞下 = null, 丒且丅丗与东丏且丁 东丟上与上丝丛丒丟 = null, int 丒丘一与上与丗丙东 = 0, Action<BannerWindow> 丐丕丏万下丒专丘与 = null, Action 七与一一业丒丄丕一 = null) { }

	public void U_HideBanner() { }

	private void Update() { }

	private static List<String> 丁七丏丗丙下上业七(BannerWindowType 丆丝丂万万万丕下丐, 丒且丅丗与东丏且丁 东丟上与上丝丛丒丟) { }

	private static string 丂丆一丑丝世丞丑丌(BannerWindowType 丆丝丂万万万丕下丐) { }

	internal bool 丂丕东丁专丁丒丕丛() { }

	private void 丂丟丑丝丏东丙丑三(bool 世丙丑丆丅丌万丟下) { }

	private void 丄丄七丒丒七上丂丅(int 东丘丙下一丂丒丙一) { }

	internal void 丅丄丕与丗丒东丝东(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丈丁丗丄丕丞丝丆丑() { }

	private GameObject 丈丄下东丏与丒丒专(BannerWindowType 丆丝丂万万万丕下丐) { }

	internal bool 丈丐不不万下丒丒上() { }

	private void 上东丗丆专丗专丗七(GameObject 丐丙东专上丕丏丝丌, BannerWindowType 丆丝丂万万万丕下丐, Func<BannerWindow, Boolean> 丑东万丑不丈与丞下, 丒且丅丗与东丏且丁 东丟上与上丝丛丒丟, int 丒丘一与上与丗丙东, Action<BannerWindow> 丐丕丏万下丒专丘与 = null, Action 七与一一业丒丄丕一 = null) { }

	private void 下丂七丆东与丞丂丂(BannerWindowType 丆丝丂万万万丕下丐, GameObject 丆丅丐丌丄世丁丟且, GameObject 三丄丌丛丏丅与丗丏) { }

	private void 与与丌丄丛丆丟丈一() { }

	internal bool 与丐七东丏与丑丞丒() { }

	private GameObject 丏专丈丒丐万东一丑(BannerWindowType 丆丝丂万万万丕下丐) { }

	[IteratorStateMachine(typeof(丟丐丐东丄丅丑不上))]
	private IEnumerator 丙业世业东丁丅三下(BannerWindowType 丆丝丂万万万丕下丐, int 东丘丙下一丂丒丙一, GameObject 丐丙东专上丕丏丝丌, List<String> 业一丆专世丗丏丂丄, Func<BannerWindow, Boolean> 丑东万丑不丈与丞下, 丒且丅丗与东丏且丁 东丟上与上丝丛丒丟, int 丒丘一与上与丗丙东, Action<BannerWindow> 丐丕丏万下丒专丘与, Action 七与一一业丒丄丕一) { }

	internal static bool 业丟不不丆丂丂丆东(int 丒丒丝上一上丏下七, int 丒丏业七丝下一与世) { }

	private bool 丛丗丅丛一且丘与丏(string 与丐丒丒与专上丕东, int 东丘丙下一丂丒丙一, 丌不万专且丆丌丂业 丐丌丞丞世丗上丘上, Action 七与一一业丒丄丕一) { }

	internal static bool 丛丗丗万丄丕一丌万(bool 丌丟与丟七丆丌上丅, GameObject 丆丅丐丌丄世丁丟且) { }

	private void 丞丕丞不丝七东业丈(int 东丘丙下一丂丒丙一) { }

	[CompilerGenerated]
	private void 丟丑丝世丐三丟丒丅() { }

}
