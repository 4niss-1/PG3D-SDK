namespace Rilisoft;

internal class BankBannersHolder : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 一且万东丗丒万世丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BannerWindowType windowType; //Field offset: 0x20
		public GameObject banner; //Field offset: 0x28
		public BankBannersHolder <>4__this; //Field offset: 0x30
		public int generation; //Field offset: 0x38
		public Action onFailed; //Field offset: 0x40
		public List<string> contentPaths; //Field offset: 0x48
		public Func<BannerWindow, bool> beforeOpenBanner; //Field offset: 0x50
		public 七业丗且不三丒世上 bannerParams; //Field offset: 0x58
		public int panelsDepthIncrement; //Field offset: 0x188
		public Action<BannerWindow> onOpened; //Field offset: 0x190
		private string <bannerPath>5__2; //Field offset: 0x198
		private 万丕业丙丙丒万丟丁 <deadline>5__3; //Field offset: 0x1A0
		private 七丒下丕丟丌下丗不 <result>5__4; //Field offset: 0x1A8
		private IEnumerator<七丒下丕丟丌下丗不> <request>5__5; //Field offset: 0x1B0
		private int <i>5__6; //Field offset: 0x1B8
		private 七丒下丕丟丌下丗不 <contentResult>5__7; //Field offset: 0x1C0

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
		public 一且万东丗丒万世丁(int <>1__state) { }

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

	private const float 七上与丟丘丞丗丏丂; //Field offset: 0x0
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x20
	[SerializeField]
	private bool _needHideByOnApplicationPause; //Field offset: 0x28
	[SerializeField]
	private Transform content; //Field offset: 0x30
	private GameObject 丟丞丐不且丁三丈丝; //Field offset: 0x38
	public BankBannersHolderInfluencer influencer; //Field offset: 0x40
	private readonly Dictionary<BannerWindowType, GameObject> 一丞专丙一丂专丄万; //Field offset: 0x48
	private readonly Dictionary<BannerWindowType, GameObject> 下七上丈丅一丒七丕; //Field offset: 0x50
	private int 上丕三丐且丞丕丗丕; //Field offset: 0x58
	private int 一丞与丅丙丂丘丄丌; //Field offset: 0x5C
	private int 丏与丘丏下不丗丞丗; //Field offset: 0x60
	private bool 且下专三三不丒丑丄; //Field offset: 0x64

	internal bool 丂与上下业丅且丙丘
	{
		 get { } //Length: 80
	}

	internal bool 七万丁下与丟丑万丏
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	internal bool 万丆万丄七下丄上三
	{
		 get { } //Length: 15
	}

	public GameObject 世一七三丌丏一丆丆
	{
		 get { } //Length: 5
	}

	public BankBannersHolder() { }

	public void ClearBackSubscription() { }

	public GameObject get_CurrentBanner() { }

	private void OnApplicationPause(bool 三丆丟世东丞专不丕) { }

	private void OnDisable() { }

	internal void Reset() { }

	public void ShowBanner(BannerWindowType 万业丗丛丈下丏丆丟, Func<BannerWindow, bool> 丐与丁丕与丕上丌丈 = null, 七业丗且不三丒世上 七丗丒与万丛丞丟丝 = null, int 丑丗下丞且万丏专丘 = 0, Action<BannerWindow> 丌东丑丑万且业七丘 = null, Action 丅与丄丛丆一三丟丟 = null) { }

	public void U_HideBanner() { }

	private void Update() { }

	[CompilerGenerated]
	private void 一七丆丙丛丈丒丐丗() { }

	private void 丁丕丙丂丅丅丏丘丅() { }

	internal bool 丂丆丅丑且三丌不丂() { }

	internal void 七丂七丞丟丁万与丆(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(一且万东丗丒万世丁))]
	private IEnumerator 七丟不丂丁丄丟与与(BannerWindowType 万业丗丛丈下丏丆丟, int 且三下丁丆丌下丑丞, GameObject 丁丑丏丞丘丏丒丑不, List<string> 丌丂万丟东丝丁丛丄, Func<BannerWindow, bool> 丐与丁丕与丕上丌丈, 七业丗且不三丒世上 七丗丒与万丛丞丟丝, int 丑丗下丞且万丏专丘, Action<BannerWindow> 丌东丑丑万且业七丘, Action 丅与丄丛丆一三丟丟) { }

	private void 丄丅业丟丑丞丝丞丘() { }

	private void 丄丑丅丄与丐与丑丅(bool 丗丗七丕万丗丄丞丂) { }

	private GameObject 丆丙业三丙业丁丒三(BannerWindowType 万业丗丛丈下丏丆丟) { }

	private void 上丞七七万业丆丑丝(BannerWindowType 万业丗丛丈下丏丆丟, GameObject 丒业丕七三一世三一, GameObject 丆丐丗丘与丒丟丛万) { }

	internal static bool 下丂丕丛丕业丕丗丐(bool 上丗丘丞丞上丒丌世, GameObject 丒业丕七三一世三一) { }

	private void 下东丄丕东丁专丟七(int 且三下丁丆丌下丑丞) { }

	private void 不丛万上世下丗业业(int 且三下丁丆丌下丑丞) { }

	private void 与丄上丞丕丑丘丟丄(GameObject 丁丑丏丞丘丏丒丑不, BannerWindowType 万业丗丛丈下丏丆丟, Func<BannerWindow, bool> 丐与丁丕与丕上丌丈, 七业丗且不三丒世上 七丗丒与万丛丞丟丝, int 丑丗下丞且万丏专丘, Action<BannerWindow> 丌东丑丑万且业七丘 = null, Action 丅与丄丛丆一三丟丟 = null) { }

	private static string 丒与丂丑下丂丕丐丄(BannerWindowType 万业丗丛丈下丏丆丟) { }

	private bool 丗东世丕不丕东丕专(string 丟丞万且万丁丏不不, int 且三下丁丆丌下丑丞, 万丕业丙丙丒万丟丁 丂专丆上且与丌丁丘, Action 丅与丄丛丆一三丟丟) { }

	private static List<string> 且丐丏专上不丏丐丏(BannerWindowType 万业丗丛丈下丏丆丟, 七业丗且不三丒世上 七丗丒与万丛丞丟丝) { }

	internal bool 世一丕不丑且且丆丅() { }

	internal bool 丘七东丝丟且业且丟() { }

	private GameObject 业丘丘七业丈丐丅业(BannerWindowType 万业丗丛丈下丏丆丟) { }

	internal static bool 丟丄丁东万丁丛丗业(int 丏一丒业丂丑丈丏丂, int 万丈丘丁丘丟下丛丐) { }

}
