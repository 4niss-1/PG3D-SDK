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
		internal get { } //Length: 5
	}

	internal CuttedOfferItem() { }

	internal CuttedOfferItem(OfferItemType 丟丆丆丐丝丙万丑且, string 丅丐丝与一丌丛丑丒, int 世丟下丝万丆丂且与 = 1) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public override bool Equals(CuttedOfferItem 丑丙与与万不世丈三) { }

	internal string get_UniqueId() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public virtual string ToString() { }

	internal static CuttedOfferItem 丟丄丗丑不三丏丄万(string 丂丙丞丄丗丌丗丆业) { }

}
