namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsUtilities
{
	public static readonly byte[] EmptyBytes; //Field offset: 0x0
	public static readonly short[] EmptyShorts; //Field offset: 0x8
	public static readonly int[] EmptyInts; //Field offset: 0x10
	public static readonly long[] EmptyLongs; //Field offset: 0x18
	internal static readonly byte[] SSL_CLIENT; //Field offset: 0x20
	internal static readonly byte[] SSL_SERVER; //Field offset: 0x28
	internal static readonly byte[][] SSL3_CONST; //Field offset: 0x30

	private static TlsUtilities() { }

	protected TlsUtilities() { }

	public static void AddSignatureAlgorithmsExtension(IDictionary extensions, IList supportedSignatureAlgorithms) { }

	internal static byte[] CalculateKeyBlock(TlsContext context, int size) { }

	internal static byte[] CalculateKeyBlock_Ssl(byte[] master_secret, byte[] random, int size) { }

	internal static byte[] CalculateMasterSecret(TlsContext context, byte[] pre_master_secret) { }

	internal static byte[] CalculateMasterSecret_Ssl(byte[] pre_master_secret, byte[] random) { }

	internal static byte[] CalculateVerifyData(TlsContext context, string asciiLabel, byte[] handshakeHash) { }

	public static void CheckUint16(int i) { }

	public static void CheckUint16(long i) { }

	public static void CheckUint24(int i) { }

	public static void CheckUint24(long i) { }

	public static void CheckUint32(long i) { }

	public static void CheckUint48(long i) { }

	public static void CheckUint64(long i) { }

	public static void CheckUint8(int i) { }

	public static void CheckUint8(long i) { }

	public static IDigest CloneHash(byte hashAlgorithm, IDigest hash) { }

	public static IDigest ClonePrfHash(int prfAlgorithm, IDigest hash) { }

	internal static byte[] Concat(byte[] a, byte[] b) { }

	public static IDigest CreateHash(byte hashAlgorithm) { }

	public static IDigest CreateHash(SignatureAndHashAlgorithm signatureAndHashAlgorithm) { }

	public static IDigest CreatePrfHash(int prfAlgorithm) { }

	public static byte[] CreateSignatureAlgorithmsExtension(IList supportedSignatureAlgorithms) { }

	public static TlsSigner CreateTlsSigner(byte clientCertificateType) { }

	public static byte[] EncodeOpaque8(byte[] buf) { }

	public static void EncodeSupportedSignatureAlgorithms(IList supportedSignatureAlgorithms, bool allowAnonymous, Stream output) { }

	public static byte[] EncodeUint16ArrayWithUint16Length(int[] uints) { }

	public static byte[] EncodeUint8ArrayWithUint8Length(byte[] uints) { }

	private static byte[][] GenSsl3Const() { }

	public static int GetCipherType(int ciphersuite) { }

	internal static short GetClientCertificateType(Certificate clientCertificate, Certificate serverCertificate) { }

	public static IList GetDefaultDssSignatureAlgorithms() { }

	public static IList GetDefaultECDsaSignatureAlgorithms() { }

	public static IList GetDefaultRsaSignatureAlgorithms() { }

	public static IList GetDefaultSupportedSignatureAlgorithms() { }

	public static int GetEncryptionAlgorithm(int ciphersuite) { }

	public static byte[] GetExtensionData(IDictionary extensions, int extensionType) { }

	public static byte GetHashAlgorithmForPrfAlgorithm(int prfAlgorithm) { }

	public static int GetKeyExchangeAlgorithm(int ciphersuite) { }

	public static int GetMacAlgorithm(int ciphersuite) { }

	public static ProtocolVersion GetMinimumVersion(int ciphersuite) { }

	public static DerObjectIdentifier GetOidForHashAlgorithm(byte hashAlgorithm) { }

	public static IList GetSignatureAlgorithmsExtension(IDictionary extensions) { }

	public static SignatureAndHashAlgorithm GetSignatureAndHashAlgorithm(TlsContext context, TlsSignerCredentials signerCredentials) { }

	public static bool HasExpectedEmptyExtensionData(IDictionary extensions, int extensionType, byte alertDescription) { }

	public static bool HasSigningCapability(byte clientCertificateType) { }

	internal static void HMacHash(IDigest digest, byte[] secret, byte[] seed, byte[] output) { }

	public static TlsSession ImportSession(byte[] sessionID, SessionParameters sessionParameters) { }

	public static bool IsAeadCipherSuite(int ciphersuite) { }

	public static bool IsBlockCipherSuite(int ciphersuite) { }

	public static bool IsSignatureAlgorithmsExtensionAllowed(ProtocolVersion clientVersion) { }

	public static bool IsSsl(TlsContext context) { }

	public static bool IsStreamCipherSuite(int ciphersuite) { }

	public static bool IsTlsV11(TlsContext context) { }

	public static bool IsTlsV11(ProtocolVersion version) { }

	public static bool IsTlsV12(ProtocolVersion version) { }

	public static bool IsTlsV12(TlsContext context) { }

	public static bool IsValidCipherSuiteForVersion(int cipherSuite, ProtocolVersion serverVersion) { }

	public static bool IsValidUint16(long i) { }

	public static bool IsValidUint16(int i) { }

	public static bool IsValidUint24(int i) { }

	public static bool IsValidUint24(long i) { }

	public static bool IsValidUint32(long i) { }

	public static bool IsValidUint48(long i) { }

	public static bool IsValidUint64(long i) { }

	public static bool IsValidUint8(long i) { }

	public static bool IsValidUint8(int i) { }

	public static IList ParseSupportedSignatureAlgorithms(bool allowAnonymous, Stream input) { }

	public static byte[] PRF(TlsContext context, byte[] secret, string asciiLabel, byte[] seed, int size) { }

	public static byte[] PRF_legacy(byte[] secret, string asciiLabel, byte[] seed, int size) { }

	internal static byte[] PRF_legacy(byte[] secret, byte[] label, byte[] labelSeed, int size) { }

	public static byte[] ReadAllOrNothing(int length, Stream input) { }

	public static Asn1Object ReadAsn1Object(byte[] encoding) { }

	public static Asn1Object ReadDerObject(byte[] encoding) { }

	public static void ReadFully(byte[] buf, Stream input) { }

	public static byte[] ReadFully(int length, Stream input) { }

	public static byte[] ReadOpaque16(Stream input) { }

	public static byte[] ReadOpaque24(Stream input) { }

	public static byte[] ReadOpaque8(Stream input) { }

	public static IList ReadSignatureAlgorithmsExtension(byte[] extensionData) { }

	public static int ReadUint16(Stream input) { }

	public static int ReadUint16(byte[] buf, int offset) { }

	public static int[] ReadUint16Array(int count, Stream input) { }

	public static int ReadUint24(Stream input) { }

	public static int ReadUint24(byte[] buf, int offset) { }

	public static long ReadUint32(Stream input) { }

	public static long ReadUint32(byte[] buf, int offset) { }

	public static long ReadUint48(byte[] buf, int offset) { }

	public static long ReadUint48(Stream input) { }

	public static byte ReadUint8(Stream input) { }

	public static byte ReadUint8(byte[] buf, int offset) { }

	public static byte[] ReadUint8Array(int count, Stream input) { }

	public static ProtocolVersion ReadVersion(byte[] buf, int offset) { }

	public static ProtocolVersion ReadVersion(Stream input) { }

	public static int ReadVersionRaw(Stream input) { }

	public static int ReadVersionRaw(byte[] buf, int offset) { }

	internal static void TrackHashAlgorithms(TlsHandshakeHash handshakeHash, IList supportedSignatureAlgorithms) { }

	internal static void ValidateKeyUsage(X509CertificateStructure c, int keyUsageBits) { }

	private static IList VectorOfOne(object obj) { }

	public static void VerifySupportedSignatureAlgorithm(IList supportedSignatureAlgorithms, SignatureAndHashAlgorithm signatureAlgorithm) { }

	public static void WriteGmtUnixTime(byte[] buf, int offset) { }

	public static void WriteOpaque16(byte[] buf, Stream output) { }

	public static void WriteOpaque24(byte[] buf, Stream output) { }

	public static void WriteOpaque8(byte[] buf, Stream output) { }

	public static void WriteUint16(int i, byte[] buf, int offset) { }

	public static void WriteUint16(int i, Stream output) { }

	public static void WriteUint16Array(int[] uints, byte[] buf, int offset) { }

	public static void WriteUint16Array(int[] uints, Stream output) { }

	public static void WriteUint16ArrayWithUint16Length(int[] uints, byte[] buf, int offset) { }

	public static void WriteUint16ArrayWithUint16Length(int[] uints, Stream output) { }

	public static void WriteUint24(int i, byte[] buf, int offset) { }

	public static void WriteUint24(int i, Stream output) { }

	public static void WriteUint32(long i, Stream output) { }

	public static void WriteUint32(long i, byte[] buf, int offset) { }

	public static void WriteUint48(long i, byte[] buf, int offset) { }

	public static void WriteUint48(long i, Stream output) { }

	public static void WriteUint64(long i, byte[] buf, int offset) { }

	public static void WriteUint64(long i, Stream output) { }

	public static void WriteUint8(byte i, Stream output) { }

	public static void WriteUint8(byte i, byte[] buf, int offset) { }

	public static void WriteUint8Array(byte[] uints, byte[] buf, int offset) { }

	public static void WriteUint8Array(byte[] uints, Stream output) { }

	public static void WriteUint8ArrayWithUint8Length(byte[] uints, byte[] buf, int offset) { }

	public static void WriteUint8ArrayWithUint8Length(byte[] uints, Stream output) { }

	public static void WriteVersion(ProtocolVersion version, byte[] buf, int offset) { }

	public static void WriteVersion(ProtocolVersion version, Stream output) { }

}
