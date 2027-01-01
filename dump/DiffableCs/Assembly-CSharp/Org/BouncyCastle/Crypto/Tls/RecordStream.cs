namespace Org.BouncyCastle.Crypto.Tls;

internal class RecordStream
{
	private const int DEFAULT_PLAINTEXT_LIMIT; //Field offset: 0x0
	internal const int TLS_HEADER_SIZE; //Field offset: 0x0
	internal const int TLS_HEADER_TYPE_OFFSET; //Field offset: 0x0
	internal const int TLS_HEADER_VERSION_OFFSET; //Field offset: 0x0
	internal const int TLS_HEADER_LENGTH_OFFSET; //Field offset: 0x0
	private TlsProtocol mHandler; //Field offset: 0x10
	private Stream mInput; //Field offset: 0x18
	private Stream mOutput; //Field offset: 0x20
	private TlsCompression mPendingCompression; //Field offset: 0x28
	private TlsCompression mReadCompression; //Field offset: 0x30
	private TlsCompression mWriteCompression; //Field offset: 0x38
	private TlsCipher mPendingCipher; //Field offset: 0x40
	private TlsCipher mReadCipher; //Field offset: 0x48
	private TlsCipher mWriteCipher; //Field offset: 0x50
	private long mReadSeqNo; //Field offset: 0x58
	private long mWriteSeqNo; //Field offset: 0x60
	private MemoryStream mBuffer; //Field offset: 0x68
	private TlsHandshakeHash mHandshakeHash; //Field offset: 0x70
	private ProtocolVersion mReadVersion; //Field offset: 0x78
	private ProtocolVersion mWriteVersion; //Field offset: 0x80
	private bool mRestrictReadVersion; //Field offset: 0x88
	private int mPlaintextLimit; //Field offset: 0x8C
	private int mCompressedLimit; //Field offset: 0x90
	private int mCiphertextLimit; //Field offset: 0x94

	internal virtual TlsHandshakeHash HandshakeHash
	{
		 get { } //Length: 5
	}

	internal virtual ProtocolVersion ReadVersion
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	internal RecordStream(TlsProtocol handler, Stream input, Stream output) { }

	private static void CheckLength(int length, int limit, byte alertDescription) { }

	private static void CheckType(byte type, byte alertDescription) { }

	internal virtual byte[] DecodeAndVerify(byte type, Stream input, int len) { }

	internal virtual void FinaliseHandshake() { }

	internal virtual void Flush() { }

	internal virtual TlsHandshakeHash get_HandshakeHash() { }

	internal virtual ProtocolVersion get_ReadVersion() { }

	private byte[] GetBufferContents() { }

	internal virtual int GetPlaintextLimit() { }

	internal virtual void Init(TlsContext context) { }

	internal virtual void NotifyHelloComplete() { }

	internal virtual TlsHandshakeHash PrepareToFinish() { }

	internal virtual bool ReadRecord() { }

	internal virtual void ReceivedReadCipherSpec() { }

	internal virtual void SafeClose() { }

	internal virtual void SentWriteCipherSpec() { }

	internal virtual void set_ReadVersion(ProtocolVersion value) { }

	internal virtual void SetPendingConnectionState(TlsCompression tlsCompression, TlsCipher tlsCipher) { }

	internal virtual void SetPlaintextLimit(int plaintextLimit) { }

	internal virtual void SetRestrictReadVersion(bool enabled) { }

	internal virtual void SetWriteVersion(ProtocolVersion writeVersion) { }

	internal virtual void UpdateHandshakeData(byte[] message, int offset, int len) { }

	internal virtual void WriteRecord(byte type, byte[] plaintext, int plaintextOffset, int plaintextLength) { }

}
