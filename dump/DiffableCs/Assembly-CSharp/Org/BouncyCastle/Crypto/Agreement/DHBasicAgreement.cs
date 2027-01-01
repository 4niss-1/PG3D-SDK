namespace Org.BouncyCastle.Crypto.Agreement;

public class DHBasicAgreement : IBasicAgreement
{
	private DHPrivateKeyParameters key; //Field offset: 0x10
	private DHParameters dhParams; //Field offset: 0x18

	public DHBasicAgreement() { }

	public virtual BigInteger CalculateAgreement(ICipherParameters pubKey) { }

	public virtual int GetFieldSize() { }

	public virtual void Init(ICipherParameters parameters) { }

}
