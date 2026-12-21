//Type is in global namespace

internal sealed class AdsUniversalView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丒丐世东专丆业丘丛
	{
		public AdsUniversalView <>4__this; //Field offset: 0x10
		public EventHandler onEnterWatching; //Field offset: 0x18
		public EventHandler onExitWatching; //Field offset: 0x20
		public Action callback; //Field offset: 0x28
		public EventHandler<与丑丕丂丐丑万丝丌> onEnterIdle; //Field offset: 0x30

		public 丒丐世东专丆业丘丛() { }

		internal void 丐丑丞七丏丕丕丅下(object sender, EventArgs e) { }

		internal void 东丅丆丆丞丒上东一(object sender, EventArgs e) { }

		internal void 东丙东不上不世一三(object sender, 与丑丕丂丐丑万丝丌 e) { }

	}

	[CompilerGenerated]
	private static Action<String> 万丄丒丒丐丞丂上不; //Field offset: 0x0
	[SerializeField]
	private GameObject state_Watch; //Field offset: 0x50
	[SerializeField]
	private GameObject state_CoolDown; //Field offset: 0x58
	[SerializeField]
	private GameObject state_NoAds; //Field offset: 0x60
	[SerializeField]
	private TimerUI nextAdTimer; //Field offset: 0x68
	[SerializeField]
	private ItemListUI itemListView; //Field offset: 0x70
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0x78
	[SerializeField]
	private Transform _rewardedVideoParent; //Field offset: 0x80
	private string 丅丞一下丅专丙丄丈; //Field offset: 0x88
	private Action 丞丘丅丝专一七丕一; //Field offset: 0x90
	private ReusableRewardedVideo 世丆丘丐丏丐丄丂专; //Field offset: 0x98
	private bool 丂丕东丌且业丌世七; //Field offset: 0xA0

	internal static event Action<String> 万丄丒丒丐丞丂上不
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal ReusableRewardedVideo 东丁丞丅三且丆丝东
	{
		internal get { } //Length: 441
	}

	public AdsUniversalView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_WatchAd() { }

	private void Update() { }

	[CompilerGenerated]
	internal static void 一七与丅业上下丙与(Action<String> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丂世东丝丂上与丁下() { }

	internal ReusableRewardedVideo 丐丅且丅丆丈丏丛且() { }

	[CompilerGenerated]
	internal static void 丒丑丗丌丝业东上丛(Action<String> 丒丂丐丘丂三丅丐丕) { }

	private void 丒丝专下专丐丛丛专() { }

	private void 丗三东丒丐丛丈丁丛(丞七专丟丈丞丙丂丝 下丂与世丑丝丈业丒) { }

	internal void 丘丅业丅不丑丟丗丟(Transform 丒上丕丏丒丞丈丂丂, string 与丒丈丝丁丛丛丘上, Action 与丅丞专丆丈丄且丞) { }

	internal void 丘丅业丅不丑丟丗丟(ReusableRewardedVideo 下下丞三丘且东且丕, string 与丒丈丝丁丛丛丘上, Action 与丅丞专丆丈丄且丞) { }

	internal void 丘丅业丅不丑丟丗丟(string 与丒丈丝丁丛丛丘上, Action 与丅丞专丆丈丄且丞) { }

	private bool 丝世丈七丛丘丅丂专(DateTime 丞丒丐且不与不三丘, Action 与丅丞专丆丈丄且丞) { }

}
