namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsClient : AbstractTlsPeer, TlsClient, TlsPeer
{
	protected TlsCipherFactory mCipherFactory; //Field offset: 0x10
	protected TlsClientContext mContext; //Field offset: 0x18
	protected IList mSupportedSignatureAlgorithms; //Field offset: 0x20
	protected int[] mNamedCurves; //Field offset: 0x28
	protected byte[] mClientECPointFormats; //Field offset: 0x30
	protected byte[] mServerECPointFormats; //Field offset: 0x38
	protected int mSelectedCipherSuite; //Field offset: 0x40
	protected short mSelectedCompressionMethod; //Field offset: 0x44
	[CompilerGenerated]
	private List<string> <HostNames>k__BackingField; //Field offset: 0x48

	public virtual ProtocolVersion ClientHelloRecordLayerVersion
	{
		 get { } //Length: 20
	}

	public virtual ProtocolVersion ClientVersion
	{
		 get { } //Length: 79
	}

	public List<string> HostNames
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public virtual bool IsFallback
	{
		 get { } //Length: 3
	}

	public virtual ProtocolVersion MinimumVersion
	{
		 get { } //Length: 79
	}

	public AbstractTlsClient() { }

	public AbstractTlsClient(TlsCipherFactory cipherFactory) { }

	protected virtual bool AllowUnexpectedServerExtension(int extensionType, byte[] extensionData) { }

	protected virtual void CheckForUnexpectedServerExtension(IDictionary serverExtensions, int extensionType) { }

	public virtual ProtocolVersion get_ClientHelloRecordLayerVersion() { }

	public virtual ProtocolVersion get_ClientVersion() { }

	[CompilerGenerated]
	public List<string> get_HostNames() { }

	public virtual bool get_IsFallback() { }

	public virtual ProtocolVersion get_MinimumVersion() { }

	public abstract TlsAuthentication GetAuthentication() { }

	public override TlsCipher GetCipher() { }

	public abstract int[] GetCipherSuites() { }

	public virtual IDictionary GetClientExtensions() { }

	public virtual IList GetClientSupplementalData() { }

	public override TlsCompression GetCompression() { }

	public virtual byte[] GetCompressionMethods() { }

	public abstract TlsKeyExchange GetKeyExchange() { }

	public virtual TlsSession GetSessionToResume() { }

	public virtual void Init(TlsClientContext context) { }

	public virtual void NotifyNewSessionTicket(NewSessionTicket newSessionTicket) { }

	public virtual void NotifySelectedCipherSuite(int selectedCipherSuite) { }

	public virtual void NotifySelectedCompressionMethod(byte selectedCompressionMethod) { }

	public virtual void NotifyServerVersion(ProtocolVersion serverVersion) { }

	public virtual void NotifySessionID(byte[] sessionID) { }

	public virtual void ProcessServerExtensions(IDictionary serverExtensions) { }

	public virtual void ProcessServerSupplementalData(IList serverSupplementalData) { }

	[CompilerGenerated]
	public void set_HostNames(List<string> value) { }

}
