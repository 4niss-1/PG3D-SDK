namespace Org.BouncyCastle.Asn1;

public class LazyAsn1InputStream : Asn1InputStream
{

	public LazyAsn1InputStream(byte[] input) { }

	public LazyAsn1InputStream(Stream inputStream) { }

	internal override DerSequence CreateDerSequence(DefiniteLengthInputStream dIn) { }

	internal override DerSet CreateDerSet(DefiniteLengthInputStream dIn) { }

}
