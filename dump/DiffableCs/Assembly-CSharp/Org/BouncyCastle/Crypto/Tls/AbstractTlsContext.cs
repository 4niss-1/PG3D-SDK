namespace Org.BouncyCastle.Crypto.Tls;

internal abstract class AbstractTlsContext : TlsContext
{
	private static long counter; //Field offset: 0x0
	private readonly IRandomGenerator mNonceRandom; //Field offset: 0x10
	private readonly SecureRandom mSecureRandom; //Field offset: 0x18
	private readonly SecurityParameters mSecurityParameters; //Field offset: 0x20
	private ProtocolVersion mClientVersion; //Field offset: 0x28
	private ProtocolVersion mServerVersion; //Field offset: 0x30
	private TlsSession mSession; //Field offset: 0x38
	private object mUserObject; //Field offset: 0x40

	public virtual ProtocolVersion ClientVersion
	{
		 get { } //Length: 5
	}

	public abstract bool IsServer
	{
		 get { } //Length: 0
	}

	public virtual IRandomGenerator NonceRandomGenerator
	{
		 get { } //Length: 5
	}

	public virtual TlsSession ResumableSession
	{
		 get { } //Length: 5
	}

	public virtual SecureRandom SecureRandom
	{
		 get { } //Length: 5
	}

	public virtual SecurityParameters SecurityParameters
	{
		 get { } //Length: 5
	}

	public virtual ProtocolVersion ServerVersion
	{
		 get { } //Length: 5
	}

	public virtual object UserObject
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private static AbstractTlsContext() { }

	internal AbstractTlsContext(SecureRandom secureRandom, SecurityParameters securityParameters) { }

	public virtual byte[] ExportKeyingMaterial(string asciiLabel, byte[] context_value, int length) { }

	public virtual ProtocolVersion get_ClientVersion() { }

	public abstract bool get_IsServer() { }

	public virtual IRandomGenerator get_NonceRandomGenerator() { }

	public virtual TlsSession get_ResumableSession() { }

	public virtual SecureRandom get_SecureRandom() { }

	public virtual SecurityParameters get_SecurityParameters() { }

	public virtual ProtocolVersion get_ServerVersion() { }

	public virtual object get_UserObject() { }

	private static long NextCounterValue() { }

	public virtual void set_UserObject(object value) { }

	internal virtual void SetClientVersion(ProtocolVersion clientVersion) { }

	internal virtual void SetResumableSession(TlsSession session) { }

	internal virtual void SetServerVersion(ProtocolVersion serverVersion) { }

}
