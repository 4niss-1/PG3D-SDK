namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsSession
{

	public bool IsResumable
	{
		 get { } //Length: 0
	}

	public byte[] SessionID
	{
		 get { } //Length: 0
	}

	public SessionParameters ExportSessionParameters() { }

	public bool get_IsResumable() { }

	public byte[] get_SessionID() { }

	public void Invalidate() { }

}
