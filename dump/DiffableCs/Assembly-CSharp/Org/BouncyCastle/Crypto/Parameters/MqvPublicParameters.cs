namespace Org.BouncyCastle.Crypto.Parameters;

public class MqvPublicParameters : ICipherParameters
{
	private readonly ECPublicKeyParameters staticPublicKey; //Field offset: 0x10
	private readonly ECPublicKeyParameters ephemeralPublicKey; //Field offset: 0x18

	public virtual ECPublicKeyParameters EphemeralPublicKey
	{
		 get { } //Length: 5
	}

	public virtual ECPublicKeyParameters StaticPublicKey
	{
		 get { } //Length: 5
	}

	public MqvPublicParameters(ECPublicKeyParameters staticPublicKey, ECPublicKeyParameters ephemeralPublicKey) { }

	public virtual ECPublicKeyParameters get_EphemeralPublicKey() { }

	public virtual ECPublicKeyParameters get_StaticPublicKey() { }

}
