namespace Org.BouncyCastle.Crypto.Tls;

public class ServerDHParams
{
	protected readonly DHPublicKeyParameters mPublicKey; //Field offset: 0x10

	public virtual DHPublicKeyParameters PublicKey
	{
		 get { } //Length: 5
	}

	public ServerDHParams(DHPublicKeyParameters publicKey) { }

	public virtual void Encode(Stream output) { }

	public virtual DHPublicKeyParameters get_PublicKey() { }

	public static ServerDHParams Parse(Stream input) { }

}
