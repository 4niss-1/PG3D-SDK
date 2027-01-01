namespace Org.BouncyCastle.Asn1;

[DefaultMember("Item")]
public abstract class Asn1Sequence : Asn1Object, IEnumerable
{
	private class Asn1SequenceParserImpl : Asn1SequenceParser, IAsn1Convertible
	{
		private readonly Asn1Sequence outer; //Field offset: 0x10
		private readonly int max; //Field offset: 0x18
		private int index; //Field offset: 0x1C

		public Asn1SequenceParserImpl(Asn1Sequence outer) { }

		public IAsn1Convertible ReadObject() { }

		public Asn1Object ToAsn1Object() { }

	}

	private readonly IList seq; //Field offset: 0x10

	public virtual int Count
	{
		 get { } //Length: 73
	}

	public virtual Asn1Encodable Item
	{
		 get { } //Length: 160
	}

	public virtual Asn1SequenceParser Parser
	{
		 get { } //Length: 132
	}

	[Obsolete("Use 'Count' property instead")]
	public int Size
	{
		 get { } //Length: 20
	}

	protected internal Asn1Sequence(int capacity) { }

	protected internal void AddObject(Asn1Encodable obj) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	public virtual int get_Count() { }

	public virtual Asn1Encodable get_Item(int index) { }

	public virtual Asn1SequenceParser get_Parser() { }

	public int get_Size() { }

	private Asn1Encodable GetCurrent(IEnumerator e) { }

	public virtual IEnumerator GetEnumerator() { }

	public static Asn1Sequence GetInstance(object obj) { }

	public static Asn1Sequence GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	[Obsolete("Use 'object[index]' syntax instead")]
	public Asn1Encodable GetObjectAt(int index) { }

	[Obsolete("Use GetEnumerator() instead")]
	public IEnumerator GetObjects() { }

	public override string ToString() { }

}
