namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsClient : TlsPeer
{

	public ProtocolVersion ClientHelloRecordLayerVersion
	{
		 get { } //Length: 0
	}

	public ProtocolVersion ClientVersion
	{
		 get { } //Length: 0
	}

	public List<string> HostNames
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsFallback
	{
		 get { } //Length: 0
	}

	public ProtocolVersion get_ClientHelloRecordLayerVersion() { }

	public ProtocolVersion get_ClientVersion() { }

	public List<string> get_HostNames() { }

	public bool get_IsFallback() { }

	public TlsAuthentication GetAuthentication() { }

	public int[] GetCipherSuites() { }

	public IDictionary GetClientExtensions() { }

	public IList GetClientSupplementalData() { }

	public byte[] GetCompressionMethods() { }

	public TlsKeyExchange GetKeyExchange() { }

	public TlsSession GetSessionToResume() { }

	public void Init(TlsClientContext context) { }

	public void NotifyNewSessionTicket(NewSessionTicket newSessionTicket) { }

	public void NotifySelectedCipherSuite(int selectedCipherSuite) { }

	public void NotifySelectedCompressionMethod(byte selectedCompressionMethod) { }

	public void NotifyServerVersion(ProtocolVersion selectedVersion) { }

	public void NotifySessionID(byte[] sessionID) { }

	public void ProcessServerExtensions(IDictionary serverExtensions) { }

	public void ProcessServerSupplementalData(IList serverSupplementalData) { }

	public void set_HostNames(List<string> value) { }

}
