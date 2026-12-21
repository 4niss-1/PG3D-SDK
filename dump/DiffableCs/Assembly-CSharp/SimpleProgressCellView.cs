//Type is in global namespace

internal sealed class SimpleProgressCellView : BaseProgressCellView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 七丞上且丅丁三丑七() { }

	}

	[CompilerGenerated]
	private static Action<SimpleProgressCellView> 丄三丒业丒丛丄与丁; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<SimpleProgressCellView> 一丘丘丒一丅与三丛; //Field offset: 0x8
	[SerializeField]
	private List<InventoryItemView> itemViews; //Field offset: 0x88
	[SerializeField]
	private List<InventoryItemView> priceView; //Field offset: 0x90
	[SerializeField]
	private List<ShowItemInfoScreenOnClick> itemInfoShower; //Field offset: 0x98
	[SerializeField]
	private ProgressCellSpinCurrencyCombiner currencyCounter; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> state_CanBuy; //Field offset: 0xA8
	[SerializeField]
	private List<GameObject> state_LockedNotEnough; //Field offset: 0xB0
	[SerializeField]
	private List<GameObject> state_LockedNeedPremium; //Field offset: 0xB8
	[SerializeField]
	private List<GameObject> state_LockedNeedPremiumAndCurrency; //Field offset: 0xC0
	[SerializeField]
	private List<GameObject> state_LockedEventCompleted; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> state_LockedByProgress; //Field offset: 0xD0
	[SerializeField]
	private List<GameObject> state_Obtained; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> enableIfCool; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> enableIfDefault; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0xF0
	[SerializeField]
	private AnimationRunner buyAnimationRunner; //Field offset: 0xF8
	private SimpleProgressView 丞丂三世七且与上丆; //Field offset: 0x100
	private 丁丄丘三世丛世与丗 与丈三一丘业丕且丁; //Field offset: 0x108

	internal static event Action<SimpleProgressCellView> 一丘丘丒一丅与三丛
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<SimpleProgressCellView> 丄三丒业丒丛丄与丁
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal SimpleProgressView 丐丐丕不丁且丑丘丁
	{
		internal get { } //Length: 8
	}

	internal 丁丄丘三世丛世与丗 东丌东丗七业丕丝丕
	{
		internal get { } //Length: 8
	}

	public SimpleProgressCellView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_Buy() { }

	public void U_BuyWithoutRewardWindow() { }

	[CompilerGenerated]
	internal static void 一丛丛丂上万丄丂丐(Action<SimpleProgressCellView> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 上丛业丗丝专丙丒且(InventoryItemView 且三业与丅一丐丒丝) { }

	[CompilerGenerated]
	internal static void 下丁丘不丛专业专丂(Action<SimpleProgressCellView> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丌丄丅丛丙丝丝丟且(Action<SimpleProgressCellView> 丒丂丐丘丂三丅丐丕) { }

	internal virtual void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	private void 丒丟丆东丗专丝丘世(InventoryItemView 且三业与丅一丐丒丝) { }

	internal 丁丄丘三世丛世与丗 丗丈下丞丐丑丗与三() { }

	internal virtual void 丘丅业丅不丑丟丗丟(万丒万丁丙七丅上丐 世上丑丅丛七丏七丂, BaseProgressView 七丒丗丆丞一丑丆丆) { }

	private void 丘且下东丑丝与七丕(bool 丟丛丄万与与丅一丛 = false) { }

	[CompilerGenerated]
	internal static void 丙丑世丝丄丈七丅丌(Action<SimpleProgressCellView> 丒丂丐丘丂三丅丐丕) { }

	internal SimpleProgressView 东三万不世丈一万丕() { }

}
