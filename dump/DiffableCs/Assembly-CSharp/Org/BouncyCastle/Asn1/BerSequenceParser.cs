namespace Org.BouncyCastle.Asn1;

public class BerSequenceParser : Asn1SequenceParser, IAsn1Convertible
{
	private readonly Asn1StreamParser _parser; //Field offset: 0x10

	internal BerSequenceParser(Asn1StreamParser parser) { }

	public IAsn1Convertible ReadObject() { }

	public Asn1Object ToAsn1Object() { }

}
