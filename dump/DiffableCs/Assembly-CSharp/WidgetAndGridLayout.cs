//Type is in global namespace

internal sealed class WidgetAndGridLayout : PGBehaviour
{
	public enum 丁丄丞业丕世丝丈丆
	{
		None = 0,
		Layout = 1,
		Grid = 2,
	}

	[SerializeField]
	internal UIWidget widget; //Field offset: 0x50
	[SerializeField]
	internal WidgetLayout mainLayout; //Field offset: 0x58
	[SerializeField]
	private MiniPoolMonoBehaviour layoutsPool; //Field offset: 0x60
	[SerializeField]
	private MiniPoolMonoBehaviour gridsPool; //Field offset: 0x68
	private List<UIWidget> 丙丕丐丄丈七与丛丈; //Field offset: 0x70
	private List<WidgetLayoutHolder> 万丙丗上丆丝一专丕; //Field offset: 0x78
	private List<GridLayoutHolder> 丈丟丑上丒丘丘丒丒; //Field offset: 0x80
	private WidgetLayoutHolder 丐丐丛七丟丝且丗丏; //Field offset: 0x88
	private GridLayoutHolder 丕丁世且丌丑一丈专; //Field offset: 0x90

	public WidgetAndGridLayout() { }

	internal void 丆业丆丛且丄东丛丑() { }

	internal void 上丆东丙丁丟丒业丟() { }

	internal void 丗丛丈丈业丈丌丌丛(UIWidget 且与专上丈万一丛丅, 丁丄丞业丕世丝丈丆 三丗一专丑丂丙不丑) { }

}
