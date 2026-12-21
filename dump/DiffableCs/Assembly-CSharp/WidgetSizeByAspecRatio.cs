//Type is in global namespace

internal sealed class WidgetSizeByAspecRatio : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__10_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 业万专下丈东不丞丝(UIRect x) { }

	}

	private struct RatioSettings
	{
		public 东丐丐世丅上丐丒丌 aspectRatio; //Field offset: 0x0
		public int width; //Field offset: 0x4
		public int height; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丝七与与丟丟丝丕丟
	{
		public 东丐丐世丅上丐丒丌 ratio; //Field offset: 0x10

		public 丝七与与丟丟丝丕丟() { }

		internal bool 丑业丞丝丌三三一万(RatioSettings x) { }

		internal bool 丗丘且丙丙丆丏丂专(RatioSettings x) { }

	}

	[SerializeField]
	private List<RatioSettings> _settings; //Field offset: 0x50
	internal UIWidget 丆世丂丐一上丌丛丐; //Field offset: 0x58
	[SerializeField]
	private List<UIRect> _anchoredRects; //Field offset: 0x60
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x68
	[SerializeField]
	private WidgetLayoutConstrained widgetLayoutConstrained; //Field offset: 0x70

	internal UIWidget 且丂一丈丐丞丛专丕
	{
		internal get { } //Length: 141
		internal set { } //Length: 13
	}

	public WidgetSizeByAspecRatio() { }

	private void OnEnable() { }

	internal UIWidget 丅丑丗丁丑上丕丅丈() { }

	internal void 丕与丈与东东丄丝丞() { }

	internal void 丝丆下七丙丙丆世丂(UIWidget 丒丂丐丘丂三丅丐丕) { }

}
