namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDssSigner : TlsDsaSigner
{

	protected override byte SignatureAlgorithm
	{
		 get { } //Length: 3
	}

	public TlsDssSigner() { }

	protected override IDsa CreateDsaImpl(byte hashAlgorithm) { }

	protected override byte get_SignatureAlgorithm() { }

	public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

}
