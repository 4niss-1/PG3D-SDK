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

		internal void 丕丝丑业世不丏东丆(UIRect x) { }

	}

	private struct RatioSettings
	{
		public 丁下丙下丏丒丏丑丗 aspectRatio; //Field offset: 0x0
		public int width; //Field offset: 0x4
		public int height; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丟七丏丏不上丄丅丛
	{
		public 丁下丙下丏丒丏丑丗 ratio; //Field offset: 0x10

		public 丟七丏丏不上丄丅丛() { }

		internal bool 且丅丏不与丄业专与(RatioSettings x) { }

		internal bool 业专丙世丂丛丅丞业(RatioSettings x) { }

	}

	[SerializeField]
	private List<RatioSettings> _settings; //Field offset: 0x50
	internal UIWidget 丕上丅丞业东丟东丌; //Field offset: 0x58
	[SerializeField]
	private List<UIRect> _anchoredRects; //Field offset: 0x60
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x68
	[SerializeField]
	private WidgetLayoutConstrained widgetLayoutConstrained; //Field offset: 0x70

	internal UIWidget 丕与不丞不丕丑与业
	{
		 get { } //Length: 141
		 set { } //Length: 13
	}

	public WidgetSizeByAspecRatio() { }

	private void OnEnable() { }

	internal void 丈丅丆丏丁丄丟东丑(UIWidget 丁丗世下七丒丑丏丒) { }

	internal void 丈丞丕上丁丝专七丆() { }

	internal UIWidget 丐丑万丈丕下丞丆世() { }

}
