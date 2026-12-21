//Type is in global namespace

internal sealed class WidgetAndGridLayout : PGBehaviour
{
	internal enum 丅丅丈一上丟业七丞 : int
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
	private List<UIWidget> 丝七丑三丅丅下丟三; //Field offset: 0x70
	private List<WidgetLayoutHolder> 丈丙丂丟丅丒不丁丘; //Field offset: 0x78
	private List<GridLayoutHolder> 七丐丂丒业下丐丁丝; //Field offset: 0x80
	private WidgetLayoutHolder 丐且丂丌丟三上东且; //Field offset: 0x88
	private GridLayoutHolder 七东丁丞与一丒一与; //Field offset: 0x90

	public WidgetAndGridLayout() { }

	internal void 一丆世上万丗丕丒丄(UIWidget 丁专丂下丁丆七与上, 丅丅丈一上丟业七丞 丅丝与上丏丌丝丝丝) { }

	internal void 上丐丏三丘万丗丑三() { }

	internal void 丌不丁丏丂丟不丌下() { }

}
