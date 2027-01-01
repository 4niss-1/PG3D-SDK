namespace Rilisoft;

internal class CuttedOfferItem : ISerializationCallbackReceiver, IEquatable<CuttedOfferItem>
{
	internal OfferItemType Type; //Field offset: 0x10
	internal string Id; //Field offset: 0x18
	internal int Count; //Field offset: 0x20
	[SerializeField]
	private string _serialized; //Field offset: 0x28

	internal string UniqueId
	{
		 get { } //Length: 5
	}

	internal CuttedOfferItem() { }

	internal CuttedOfferItem(OfferItemType 丝下专丂下与丛东丏, string 不丟丏丑丆丄丝丛丑, int 丘丙丝与专丆东丞丘 = 1) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	public bool Equals(CuttedOfferItem 丆丘丒丘与丝丗丗万) { }

	internal string get_UniqueId() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public override string ToString() { }

	internal static CuttedOfferItem 万丅世丘丁丕丕丞丗(string 且七丕丏丒丅丝七丑) { }

}
