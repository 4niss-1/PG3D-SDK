//Type is in global namespace

internal class SimpleProgressView : BaseProgressView
{
	[SerializeField]
	private TemplateEventScrollHelper scrollHelper; //Field offset: 0x130
	[SerializeField]
	private UIWidget scrollWidget; //Field offset: 0x138
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0x140
	[SerializeField]
	private MessageBannerView messageBannerView; //Field offset: 0x148
	[SerializeField]
	private List<GameObject> buttons_Glow; //Field offset: 0x150
	[SerializeField]
	private bool applyTopOffset; //Field offset: 0x158
	[SerializeField]
	private int topOffset_CurrencyList; //Field offset: 0x15C
	[SerializeField]
	private int oneLineOffset_CurrencyList; //Field offset: 0x160
	[FormerlySerializedAs("disableObtainedCells")]
	[SerializeField]
	private bool showOnlyCurrentNotObtainedCell; //Field offset: 0x164
	[SerializeField]
	private string cantBuyByPriceKey; //Field offset: 0x168
	protected SimpleProgressCellView 与丂下与专丅丒丙三; //Field offset: 0x170
	private 一丞丈丙丂丏丛丌万 丞丂三世七且与上丆; //Field offset: 0x178

	internal 一丞丈丙丂丏丛丌万 丐丐丕不丁且丑丘丁
	{
		internal get { } //Length: 8
	}

	public SimpleProgressView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void 丂专下上下专丟万东(SimpleProgressCellView 世上丑丅丛七丏七丂) { }

	private void 丕三丕丏丐丌业丞不(万丒万丁丙七丅上丐 世上丑丅丛七丏七丂, 三丈丝不丅三丁丏一 上丘东丕丒丟丄上丁) { }

	internal virtual void 丘丅业丅不丑丟丗丟(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	internal 一丞丈丙丂丏丛丌万 东三万不世丈一万丕() { }

	protected virtual void 丟一丈丙丑万上丗丙() { }

}
