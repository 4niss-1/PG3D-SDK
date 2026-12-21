//Type is in global namespace

internal sealed class WheelV2StateView : TemplateEventProgressViewComonentBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WheelProgressCellView, Int32> <>9__47_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丒世丒丗丄丛丗丐丕(WheelProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 下丄丁万世丅丞丑七
	{
		public string key; //Field offset: 0x10

		public 下丄丁万世丅丞丑七() { }

		internal string 丝且丂与世上丘专万(int seconds) { }

	}

	[CompilerGenerated]
	private sealed class 丗不业万丏专三丟丞
	{
		public 七丗丛丁丗与三不万 price; //Field offset: 0x10

		public 丗不业万丏专三丟丞() { }

		internal string 与不丐丟上万上丅丄(int real) { }

	}

	[CompilerGenerated]
	private sealed class 丙丗丝丗丆丛丙丅一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelV2StateView <>4__this; //Field offset: 0x20
		public WheelProgressView progressView; //Field offset: 0x28
		public 丛丝丌丟丆丕且丐一 spun; //Field offset: 0x30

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
		public 丙丗丝丗丆丛丙丅一(int <>1__state) { }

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

	private static readonly Dictionary<Int32, Int32> 世不丌丞丁一丏丏丘; //Field offset: 0x0
	private const float 上七丈上丏丙且丂七; //Field offset: 0x0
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
	private readonly 丂丟丐丌丑丆丂不丒 丄下丒与丟专万丟不; //Field offset: 0x110
	private 丛丝丌丟丆丕且丐一 丝万丝丞丕丌丟丗丁; //Field offset: 0x118
	private UIKitPriceBadgeApplier 不与丄丙丁丛专万丂; //Field offset: 0x120
	private UIKitPriceBadgeApplier 丆丟丅业丐丕三丌上; //Field offset: 0x128
	private TemplateEventViewComonentCurrencyList 丐丂丐丞丁丏上丂丘; //Field offset: 0x130
	private GameObject 下世丆七一丄世丘与; //Field offset: 0x138
	private Coroutine 丗丘丝丕丅丄一万丘; //Field offset: 0x140
	private 丛不上世世丏丞丕丝 专专丛专丁东上且下; //Field offset: 0x148
	private Coroutine 丅丈丈丆丙丗丞丝丒; //Field offset: 0x150

	private static WheelV2StateView() { }

	public WheelV2StateView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_BuyPaidSpin() { }

	public void U_CloseChances() { }

	public void U_CloseHowItWorks() { }

	public void U_ShowChances() { }

	public void U_ShowHowItWorks() { }

	private bool 一丘丅丐丌丌丑丝世(WheelProgressView 七丒丗丆丞一丑丆丆, 丛丝丌丟丆丕且丐一 下丙丝业丏世丌下丛) { }

	private GameObject 丁丅丞业丝下下且专(丟丁不丆一丙丏世业 丄三丌丟上东三专丂) { }

	private void 丁丟丙上丄丆丛与丘(bool 与丞下专下与丕丄一) { }

	private void 丆丄丟丕丅专上丌一(TimerUI 丗丛与丝丂丟业上丗, 专与丕丘丛丐丕丒丛 且专丆丑与丂丟不与, bool 与丞下专下与丕丄一) { }

	private void 丈丂丙丘业丗丏丞丏(GameObject 丑丈丈丂丄丟东丁丄) { }

	private static string 三万丅万丂丄与下丑(专与丕丘丛丐丕丒丛 且专丆丑与丂丟不与) { }

	private void 上业丙丘下不与丁丆(WheelProgressView 七丒丗丆丞一丑丆丆, GameObject 丄三丌丟上东三专丂) { }

	private void 上丝丅丛丆不三丞七(bool 与丞下专下与丕丄一, 一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专) { }

	private static int 下与上丁丑世万三丁(string 业下七且世下专丌且) { }

	private void 下丑不丏一且不下业(丛丝丌丟丆丕且丐一 万丝丝丗丑上与丄丒) { }

	private void 丌上丐丝丆专丘丏丛() { }

	private 丛丝丌丟丆丕且丐一 丏丙丟东丕东丟下丁() { }

	private void 丑不丒七丄丒世丏且(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	private void 丒丝专下专丐丛丛专() { }

	private bool 且万丅世三且丘丗丒(GameObject 丄三丌丟上东三专丂) { }

	private string 且与三专丑万世业丑() { }

	private void 且东丙丞万七三不世(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, int 与丐丘丏丗丌丁丒丑, 丟丁不丆一丙丏世业 丄三丌丟上东三专丂) { }

	internal virtual void 丘丅业丅不丑丟丗丟(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	private void 丙业丞万丈丞专丟与(bool 与丞下专下与丕丄一) { }

	private bool 丙丝丂业且丌丘丌三(丛丝丌丟丆丕且丐一 下丙丝业丏世丌下丛) { }

	private void 业丞专万丈丏丒丅丁() { }

	private WheelProgressView 丝丏一丞丙丁下专丛() { }

	[IteratorStateMachine(typeof(丙丗丝丗丆丛丙丅一))]
	private IEnumerator 丝丞丆丗丑丗丌丗业(WheelProgressView 七丒丗丆丞一丑丆丆, 丛丝丌丟丆丕且丐一 下丙丝业丏世丌下丛) { }

}
