namespace Org.BouncyCastle.Crypto.Agreement;

public class ECDHBasicAgreement : IBasicAgreement
{
	protected internal ECPrivateKeyParameters privKey; //Field offset: 0x10

	public ECDHBasicAgreement() { }

	public virtual BigInteger CalculateAgreement(ICipherParameters pubKey) { }

	public virtual int GetFieldSize() { }

	public virtual void Init(ICipherParameters parameters) { }

}
