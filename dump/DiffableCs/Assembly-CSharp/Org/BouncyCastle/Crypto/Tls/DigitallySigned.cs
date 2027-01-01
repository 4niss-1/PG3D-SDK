namespace Org.BouncyCastle.Crypto.Tls;

public class DigitallySigned
{
	protected readonly SignatureAndHashAlgorithm mAlgorithm; //Field offset: 0x10
	protected readonly byte[] mSignature; //Field offset: 0x18

	public virtual SignatureAndHashAlgorithm Algorithm
	{
		 get { } //Length: 5
	}

	public virtual byte[] Signature
	{
		 get { } //Length: 5
	}

	public DigitallySigned(SignatureAndHashAlgorithm algorithm, byte[] signature) { }

	public virtual void Encode(Stream output) { }

	public virtual SignatureAndHashAlgorithm get_Algorithm() { }

	public virtual byte[] get_Signature() { }

	public static DigitallySigned Parse(TlsContext context, Stream input) { }

}
