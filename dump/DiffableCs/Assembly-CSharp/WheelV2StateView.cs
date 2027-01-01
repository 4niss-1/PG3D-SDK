//Type is in global namespace

internal sealed class WheelV2StateView : TemplateEventProgressViewComonentBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WheelProgressCellView, int> <>9__52_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丟专一三丙上丁丆丌(WheelProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 三丄上丄丈世丟丟丝
	{
		public 丅万丟丂丆丙且一丂 price; //Field offset: 0x10

		public 三丄上丄丈世丟丟丝() { }

		internal string 东丑丄东丒丆丒三专(int real) { }

	}

	[CompilerGenerated]
	private sealed class 丌丝丁丝丒东丛不上
	{
		public WheelV2StateView <>4__this; //Field offset: 0x10
		public long timerEndTime; //Field offset: 0x18
		public string key; //Field offset: 0x20

		public 丌丝丁丝丒东丛不上() { }

		internal string 丆丈与丒东丂丈丗一(int seconds) { }

		internal void 专不丐丑三万丑一丐() { }

	}

	[CompilerGenerated]
	private sealed class 丟与与万且且专不世 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelV2StateView <>4__this; //Field offset: 0x20
		public WheelProgressView progressView; //Field offset: 0x28
		public 世丕丐世丙专丁世丘 spun; //Field offset: 0x30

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
		public 丟与与万且且专不世(int <>1__state) { }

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

	private static readonly Dictionary<int, int> 下丐丘专丑丑业丁东; //Field offset: 0x0
	private const float 一丟专下丗丂丙上丆; //Field offset: 0x0
	[SerializeField]
	private UILabel hintLabel; //Field offset: 0x58
	[SerializeField]
	private UILabel descriptionLabel; //Field offset: 0x60
	[SerializeField]
	private UILabel battlesCounterLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject battlesCounterRoot; //Field offset: 0x70
	[SerializeField]
	private TimerUI timer; //Field offset: 0x78
	[SerializeField]
	private TimerUI claimedTimer; //Field offset: 0x80
	[SerializeField]
	private GameObject claimedRoot; //Field offset: 0x88
	[SerializeField]
	[Space]
	private GameObject spinButton; //Field offset: 0x90
	[SerializeField]
	private UILabel spinButtonLabel; //Field offset: 0x98
	[SerializeField]
	private GameObject toBattleButton; //Field offset: 0xA0
	[SerializeField]
	private GameObject payResourceButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject payInAppButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject priceBar; //Field offset: 0xB8
	[SerializeField]
	private GameObject priceBarStoreButton; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private GameObject bronzeVisual; //Field offset: 0xC8
	[SerializeField]
	private GameObject silverVisual; //Field offset: 0xD0
	[SerializeField]
	private GameObject goldVisual; //Field offset: 0xD8
	[SerializeField]
	private Animator wheelChangeAnimator; //Field offset: 0xE0
	[SerializeField]
	private string wheelChangeTrigger; //Field offset: 0xE8
	[SerializeField]
	private AudioClip wheelChangeSound; //Field offset: 0xF0
	[SerializeField]
	private WheelProgressView wheelProgressView; //Field offset: 0xF8
	[SerializeField]
	[Space]
	private LootBoxDropInfoView chancesBanner; //Field offset: 0x100
	[SerializeField]
	private GameObject howItWorksWindow; //Field offset: 0x108
	private readonly 丂一丂丗丟丛业丆万 丘丙且万丗且丝丐丆; //Field offset: 0x110
	private 世丕丐世丙专丁世丘 一丅丌与丞与丒丂业; //Field offset: 0x118
	private UIKitPriceBadgeApplier 且世上丆丏丑丅丝且; //Field offset: 0x120
	private UIKitPriceBadgeApplier 丞上下丌专一丛专丏; //Field offset: 0x128
	private TemplateEventViewComonentCurrencyList 万丙丙丕丄丅丒一且; //Field offset: 0x130
	private GameObject 丈专丞丗丈下丅丟专; //Field offset: 0x138
	private Coroutine 世丒下丈三业世下不; //Field offset: 0x140
	private 丄与丝丏丆专东丌上 丟七丘丒与丘丙上丟; //Field offset: 0x148
	private Coroutine 丛丈上且不丆世专丅; //Field offset: 0x150
	private Nullable<long> 丄且丙丂丁丌三丙丕; //Field offset: 0x158

	private static WheelV2StateView() { }

	public WheelV2StateView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_BuyPaidSpin() { }

	public void U_CloseChances() { }

	public void U_CloseHowItWorks() { }

	public void U_ShowChances() { }

	public void U_ShowHowItWorks() { }

	private WheelProgressView 一丞东丏上三专且东() { }

	internal static void 七东世丈丈丁丆丆一(UILabel 东丄丗丕丆丅丟丌丑, string 丄七丏丝万万丈三且, bool 世丈丄上丌丛丘丑丘) { }

	private void 丅下七上丕丌丝与丞(bool 世丈丄上丌丛丘丑丘, 专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙) { }

	internal override void 丅丞与业世七丂万丂(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	private void 丆一专丝丒丗丄世一() { }

	private void 丈丏丌世专下与丛不(丂丂丅丗丝丕丝丅业 下上丞丐专三丁三丕, 专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙) { }

	private void 丈丕业丕且丑丒七东() { }

	internal static bool 三丏丆不丏丁专丑业(bool 丒一七丈下东丛丟丞, bool 丙丂与与万业丑与丕, bool 业上业与丗东东丆不) { }

	private void 与七丕丂一丟丆丑丞(TimerUI 世丐不世不东万丘丈, 丂丂丅丗丝丕丝丅业 下上丞丐专三丁三丕, bool 世丈丄上丌丛丘丑丘) { }

	private bool 丑丁万丞丈七业下丞(WheelProgressView 不七业世丞且丆丅丝) { }

	private void 丑上世业万丂下丘丄(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, int 业丕与三丏且东丌丐, 万丌专丆上丌上专丒 丑七丂业丛丌丞丞丒) { }

	private void 专丁丙不上一丒与丆() { }

	private void 丗三丛业丐世东丁丁(long 丌丑丝世丏丞丅丑丆) { }

	private void 且专丁丁丆万万丕丏(bool 世丈丄上丌丛丘丑丘) { }

	private void 丕丅万与丄丂丙一丗(GameObject 丟丝丛上丑不丛丒业) { }

	private void 丕丙东丑下丂丅丄丏(WheelProgressView 不七业世丞且丆丅丝, GameObject 丑七丂业丛丌丞丞丒) { }

	private 世丕丐世丙专丁世丘 世万不万丂世丈东丄() { }

	private static int 世下上三丝丕丏一世(string 丑丛丗世且三专丄丅) { }

	private bool 丘专不丟丏丈丁丒专(WheelProgressView 不七业世丞且丆丅丝, 世丕丐世丙专丁世丘 丒且丗丝丄万且丑丑) { }

	private void 丙业万丌不东丟丗丄(bool 世丈丄上丌丛丘丑丘) { }

	private GameObject 业丐丘丐丑世世丁不(万丌专丆上丌上专丒 丑七丂业丛丌丞丞丒) { }

	private void 业丒丈万万丒丅且与() { }

	[IteratorStateMachine(typeof(丟与与万且且专不世))]
	private IEnumerator 业丞丙专丂丟丆不业(WheelProgressView 不七业世丞且丆丅丝, 世丕丐世丙专丁世丘 丒且丗丝丄万且丑丑) { }

	private void 丛丞丞世丐不丗丞与(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	private void 东三世丐丄丈东业七(世丕丐世丙专丁世丘 东下丛不丟不丐东丑) { }

	private static string 丞丈丒丒三一丞丟不(丂丂丅丗丝丕丝丅业 下上丞丐专三丁三丕) { }

	private bool 丞丏业东且与专丗丝(GameObject 丑七丂业丛丌丞丞丒) { }

	private string 丟丟丞丄丙丄丛万万() { }

}
