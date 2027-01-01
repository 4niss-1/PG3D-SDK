namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsProtocol
{
	internal class HandshakeMessage : MemoryStream
	{

		internal HandshakeMessage(byte handshakeType) { }

		internal HandshakeMessage(byte handshakeType, int length) { }

		internal void Write(byte[] data) { }

		internal void WriteToRecordStream(TlsProtocol protocol) { }

	}

	private static readonly string TLS_ERROR_MESSAGE; //Field offset: 0x0
	protected const short ADS_MODE_0_N_FIRSTONLY; //Field offset: 0x0
	protected const short ADS_MODE_0_N; //Field offset: 0x0
	protected const short ADS_MODE_1_Nsub1; //Field offset: 0x0
	protected const short CS_END; //Field offset: 0x0
	protected const short CS_SERVER_FINISHED; //Field offset: 0x0
	protected const short CS_SERVER_SESSION_TICKET; //Field offset: 0x0
	protected const short CS_CLIENT_FINISHED; //Field offset: 0x0
	protected const short CS_CERTIFICATE_VERIFY; //Field offset: 0x0
	protected const short CS_CLIENT_KEY_EXCHANGE; //Field offset: 0x0
	protected const short CS_CLIENT_CERTIFICATE; //Field offset: 0x0
	protected const short CS_SERVER_HELLO_DONE; //Field offset: 0x0
	protected const short CS_CERTIFICATE_REQUEST; //Field offset: 0x0
	protected const short CS_SERVER_KEY_EXCHANGE; //Field offset: 0x0
	protected const short CS_CERTIFICATE_STATUS; //Field offset: 0x0
	protected const short CS_SERVER_CERTIFICATE; //Field offset: 0x0
	protected const short CS_SERVER_SUPPLEMENTAL_DATA; //Field offset: 0x0
	protected const short CS_SERVER_HELLO; //Field offset: 0x0
	protected const short CS_CLIENT_HELLO; //Field offset: 0x0
	protected const short CS_START; //Field offset: 0x0
	protected const short CS_CLIENT_SUPPLEMENTAL_DATA; //Field offset: 0x0
	private ByteQueue mApplicationDataQueue; //Field offset: 0x10
	private ByteQueue mAlertQueue; //Field offset: 0x18
	private ByteQueue mHandshakeQueue; //Field offset: 0x20
	internal RecordStream mRecordStream; //Field offset: 0x28
	protected SecureRandom mSecureRandom; //Field offset: 0x30
	private TlsStream mTlsStream; //Field offset: 0x38
	private bool mClosed; //Field offset: 0x40
	private bool mFailedWithError; //Field offset: 0x41
	private bool mAppDataReady; //Field offset: 0x42
	private bool mAppDataSplitEnabled; //Field offset: 0x43
	private int mAppDataSplitMode; //Field offset: 0x44
	private byte[] mExpectedVerifyData; //Field offset: 0x48
	protected TlsSession mTlsSession; //Field offset: 0x50
	protected SessionParameters mSessionParameters; //Field offset: 0x58
	protected SecurityParameters mSecurityParameters; //Field offset: 0x60
	protected Certificate mPeerCertificate; //Field offset: 0x68
	protected int[] mOfferedCipherSuites; //Field offset: 0x70
	protected byte[] mOfferedCompressionMethods; //Field offset: 0x78
	protected IDictionary mClientExtensions; //Field offset: 0x80
	protected IDictionary mServerExtensions; //Field offset: 0x88
	protected short mConnectionState; //Field offset: 0x90
	protected bool mResumedSession; //Field offset: 0x92
	protected bool mReceivedChangeCipherSpec; //Field offset: 0x93
	protected bool mSecureRenegotiation; //Field offset: 0x94
	protected bool mAllowCertificateStatus; //Field offset: 0x95
	protected bool mExpectSessionTicket; //Field offset: 0x96
	protected bool mBlocking; //Field offset: 0x97
	protected ByteQueueStream mInputBuffers; //Field offset: 0x98
	protected ByteQueueStream mOutputBuffer; //Field offset: 0xA0

	protected abstract TlsContext Context
	{
		 get { } //Length: 0
	}

	internal abstract AbstractTlsContext ContextAdmin
	{
		 get { } //Length: 0
	}

	public virtual bool IsClosed
	{
		 get { } //Length: 24
	}

	protected abstract TlsPeer Peer
	{
		 get { } //Length: 0
	}

	public virtual Stream Stream
	{
		 get { } //Length: 104
	}

	private static TlsProtocol() { }

	public TlsProtocol(SecureRandom secureRandom) { }

	public TlsProtocol(Stream stream, SecureRandom secureRandom) { }

	public TlsProtocol(Stream input, Stream output, SecureRandom secureRandom) { }

	protected internal virtual int ApplicationDataAvailable() { }

	protected virtual void ApplyMaxFragmentLengthExtension() { }

	protected internal static void AssertEmpty(MemoryStream buf) { }

	protected virtual void BlockForHandshake() { }

	protected virtual void CheckReceivedChangeCipherSpec(bool expected) { }

	protected virtual void CleanupHandshake() { }

	public virtual void Close() { }

	protected virtual void CompleteHandshake() { }

	protected internal static byte[] CreateRandomBlock(bool useGmtUnixTime, IRandomGenerator randomGenerator) { }

	protected internal static byte[] CreateRenegotiationInfo(byte[] renegotiated_connection) { }

	protected virtual byte[] CreateVerifyData(bool isServer) { }

	protected internal static void EstablishMasterSecret(TlsContext context, TlsKeyExchange keyExchange) { }

	protected virtual void FailWithError(byte alertLevel, byte alertDescription, string message, Exception cause) { }

	protected internal virtual void Flush() { }

	protected abstract TlsContext get_Context() { }

	internal abstract AbstractTlsContext get_ContextAdmin() { }

	public virtual bool get_IsClosed() { }

	protected abstract TlsPeer get_Peer() { }

	public virtual Stream get_Stream() { }

	public virtual int GetAvailableInputBytes() { }

	public virtual int GetAvailableOutputBytes() { }

	protected internal static byte[] GetCurrentPrfHash(TlsContext context, TlsHandshakeHash handshakeHash, byte[] sslSender) { }

	protected internal static int GetPrfAlgorithm(TlsContext context, int ciphersuite) { }

	protected virtual void HandleChangeCipherSpecMessage() { }

	protected virtual void HandleClose(bool user_canceled) { }

	protected abstract void HandleHandshakeMessage(byte type, byte[] buf) { }

	protected virtual void HandleWarningMessage(byte description) { }

	protected virtual void InvalidateSession() { }

	public virtual void OfferInput(byte[] input) { }

	public virtual void OfferOutput(byte[] buffer, int offset, int length) { }

	private void ProcessAlert() { }

	private void ProcessApplicationData() { }

	private void ProcessChangeCipherSpec(byte[] buf, int off, int len) { }

	protected virtual void ProcessFinishedMessage(MemoryStream buf) { }

	private void ProcessHandshake() { }

	protected virtual short ProcessMaxFragmentLengthExtension(IDictionary clientExtensions, IDictionary serverExtensions, byte alertDescription) { }

	protected internal void ProcessRecord(byte protocol, byte[] buf, int offset, int len) { }

	protected virtual void RaiseAlert(byte alertLevel, byte alertDescription, string message, Exception cause) { }

	protected virtual void RaiseWarning(byte alertDescription, string message) { }

	protected internal virtual int ReadApplicationData(byte[] buf, int offset, int len) { }

	protected internal static IDictionary ReadExtensions(MemoryStream input) { }

	public virtual int ReadInput(byte[] buffer, int offset, int length) { }

	public virtual int ReadOutput(byte[] buffer, int offset, int length) { }

	protected internal static IList ReadSupplementalDataMessage(MemoryStream input) { }

	protected virtual void RefuseRenegotiation() { }

	protected virtual void SafeReadRecord() { }

	protected virtual void SafeWriteRecord(byte type, byte[] buf, int offset, int len) { }

	protected virtual void SendCertificateMessage(Certificate certificate) { }

	protected virtual void SendChangeCipherSpecMessage() { }

	protected virtual void SendFinishedMessage() { }

	protected virtual void SendSupplementalDataMessage(IList supplementalData) { }

	protected virtual void SetAppDataSplitMode(int appDataSplitMode) { }

	protected internal virtual void WriteData(byte[] buf, int offset, int len) { }

	protected internal static void WriteExtensions(Stream output, IDictionary extensions) { }

	protected virtual void WriteHandshakeMessage(byte[] buf, int off, int len) { }

	protected internal static void WriteSelectedExtensions(Stream output, IDictionary extensions, bool selectEmpty) { }

	protected internal static void WriteSupplementalData(Stream output, IList supplementalData) { }

}
