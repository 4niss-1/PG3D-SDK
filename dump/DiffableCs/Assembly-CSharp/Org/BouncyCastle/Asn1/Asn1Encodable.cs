namespace Org.BouncyCastle.Asn1;

public abstract class Asn1Encodable : IAsn1Convertible
{
	public const string Der; //Field offset: 0x0
	public const string Ber; //Field offset: 0x0

	protected Asn1Encodable() { }

	public sealed override bool Equals(object obj) { }

	public byte[] GetDerEncoded() { }

	public byte[] GetEncoded() { }

	public byte[] GetEncoded(string encoding) { }

	public sealed override int GetHashCode() { }

	public abstract Asn1Object ToAsn1Object() { }

}
