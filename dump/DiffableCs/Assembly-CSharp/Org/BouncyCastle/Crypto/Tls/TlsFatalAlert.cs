namespace Org.BouncyCastle.Crypto.Tls;

public class TlsFatalAlert : IOException
{
	private readonly byte alertDescription; //Field offset: 0x90

	public virtual byte AlertDescription
	{
		 get { } //Length: 8
	}

	public TlsFatalAlert(byte alertDescription) { }

	public TlsFatalAlert(byte alertDescription, Exception alertCause) { }

	public virtual byte get_AlertDescription() { }

}
