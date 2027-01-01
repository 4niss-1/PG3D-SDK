namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsSessionImpl : TlsSession
{
	internal readonly byte[] mSessionID; //Field offset: 0x10
	internal SessionParameters mSessionParameters; //Field offset: 0x18

	public virtual bool IsResumable
	{
		 get { } //Length: 146
	}

	public virtual byte[] SessionID
	{
		 get { } //Length: 140
	}

	internal TlsSessionImpl(byte[] sessionID, SessionParameters sessionParameters) { }

	public virtual SessionParameters ExportSessionParameters() { }

	public virtual bool get_IsResumable() { }

	public virtual byte[] get_SessionID() { }

	public virtual void Invalidate() { }

}
