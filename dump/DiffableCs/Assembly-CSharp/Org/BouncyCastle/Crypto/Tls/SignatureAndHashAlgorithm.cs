namespace Org.BouncyCastle.Crypto.Tls;

public class SignatureAndHashAlgorithm
{
	protected readonly byte mHash; //Field offset: 0x10
	protected readonly byte mSignature; //Field offset: 0x11

	public virtual byte Hash
	{
		 get { } //Length: 5
	}

	public virtual byte Signature
	{
		 get { } //Length: 5
	}

	public SignatureAndHashAlgorithm(byte hash, byte signature) { }

	public virtual void Encode(Stream output) { }

	public override bool Equals(object obj) { }

	public virtual byte get_Hash() { }

	public virtual byte get_Signature() { }

	public override int GetHashCode() { }

	public static SignatureAndHashAlgorithm Parse(Stream input) { }

}
