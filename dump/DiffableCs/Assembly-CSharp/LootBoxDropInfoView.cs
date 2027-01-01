//Type is in global namespace

internal sealed class LootBoxDropInfoView : PGBehaviour
{
	[SerializeField]
	private InventoryItemView chestItemView; //Field offset: 0x50
	[SerializeField]
	private GameObject holder; //Field offset: 0x58
	[SerializeField]
	private GameObject showButton; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> disableOnShow; //Field offset: 0x68
	[SerializeField]
	private DropInfoView dropInfoView; //Field offset: 0x70
	[SerializeField]
	private UILabel header; //Field offset: 0x78
	private 下丂丕丄丅丒万丆丆 丞世丒世丕丆丂丂丅; //Field offset: 0x80
	private 丅丒东丙丝一万不七 丅东丝丙万不丗丗丌; //Field offset: 0x88
	private IDisposable 东下丁丞万丁丒七一; //Field offset: 0x90
	private 丄丅丏上丐丏丛世丛 上丂丝丑且专三丒不; //Field offset: 0x98
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"item", "percent"})]
	private List<ValueTuple<丅万丟丂丆丙且一丂, decimal>> 丘丄东丛丑丆与三三; //Field offset: 0xA0
	private string 东丆丈丄一丙上丌丂; //Field offset: 0xA8

	public LootBoxDropInfoView() { }

	public void U_Hide() { }

	public void U_Show() { }

	internal void 丅专丝丛丙丕丛丟丂(List<ValueTuple<丅万丟丂丆丙且一丂, decimal>> 万下丈万下丑丄丕丑, string 丒世万东七专丗业丞 = null) { }

	internal void 丅丞与业世七丂万丂(下丂丕丄丅丒万丆丆 丑东丘丟下丏三七丏, 丄丅丏上丐丏丛世丛 丁丕丐丕丗丞三丝丁 = null) { }

	internal void 丞三与丏下七丅丞丈(丄丅丏上丐丏丛世丛 丁丕丐丕丗丞三丝丁, string 丕丗丞丙丐丟丕三丕) { }

}
