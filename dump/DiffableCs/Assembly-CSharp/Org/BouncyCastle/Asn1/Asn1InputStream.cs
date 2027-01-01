namespace Org.BouncyCastle.Asn1;

public class Asn1InputStream : FilterStream
{
	private readonly int limit; //Field offset: 0x30
	private readonly byte[][] tmpBuffers; //Field offset: 0x38

	public Asn1InputStream(Stream inputStream) { }

	public Asn1InputStream(Stream inputStream, int limit) { }

	public Asn1InputStream(byte[] input) { }

	internal virtual Asn1EncodableVector BuildDerEncodableVector(DefiniteLengthInputStream dIn) { }

	internal Asn1EncodableVector BuildEncodableVector() { }

	private Asn1Object BuildObject(int tag, int tagNo, int length) { }

	internal virtual DerSequence CreateDerSequence(DefiniteLengthInputStream dIn) { }

	internal virtual DerSet CreateDerSet(DefiniteLengthInputStream dIn) { }

	internal static Asn1Object CreatePrimitiveDerObject(int tagNo, DefiniteLengthInputStream defIn, byte[][] tmpBuffers) { }

	internal static int FindLimit(Stream input) { }

	internal static byte[] GetBuffer(DefiniteLengthInputStream defIn, byte[][] tmpBuffers) { }

	internal static int ReadLength(Stream s, int limit) { }

	public Asn1Object ReadObject() { }

	internal static int ReadTagNumber(Stream s, int tag) { }

}
