namespace Org.BouncyCastle.Asn1;

[DefaultMember("Item")]
internal class LazyDerSet : DerSet
{
	private byte[] encoded; //Field offset: 0x18

	public override int Count
	{
		 get { } //Length: 31
	}

	public override Asn1Encodable Item
	{
		 get { } //Length: 45
	}

	internal LazyDerSet(byte[] encoded) { }

	internal override void Encode(DerOutputStream derOut) { }

	public override int get_Count() { }

	public override Asn1Encodable get_Item(int index) { }

	public override IEnumerator GetEnumerator() { }

	private void Parse() { }

}
