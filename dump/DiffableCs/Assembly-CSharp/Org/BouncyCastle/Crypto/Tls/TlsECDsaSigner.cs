namespace Org.BouncyCastle.Crypto.Tls;

public class TlsECDsaSigner : TlsDsaSigner
{

	protected override byte SignatureAlgorithm
	{
		 get { } //Length: 3
	}

	public TlsECDsaSigner() { }

	protected override IDsa CreateDsaImpl(byte hashAlgorithm) { }

	protected override byte get_SignatureAlgorithm() { }

	public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

}
