namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsExtensionsUtilities
{

	protected TlsExtensionsUtilities() { }

	public static void AddEncryptThenMacExtension(IDictionary extensions) { }

	public static void AddExtendedMasterSecretExtension(IDictionary extensions) { }

	public static void AddHeartbeatExtension(IDictionary extensions, HeartbeatExtension heartbeatExtension) { }

	public static void AddMaxFragmentLengthExtension(IDictionary extensions, byte maxFragmentLength) { }

	public static void AddPaddingExtension(IDictionary extensions, int dataLength) { }

	public static void AddServerNameExtension(IDictionary extensions, ServerNameList serverNameList) { }

	public static void AddStatusRequestExtension(IDictionary extensions, CertificateStatusRequest statusRequest) { }

	public static void AddTruncatedHMacExtension(IDictionary extensions) { }

	public static byte[] CreateEmptyExtensionData() { }

	public static byte[] CreateEncryptThenMacExtension() { }

	public static byte[] CreateExtendedMasterSecretExtension() { }

	public static byte[] CreateHeartbeatExtension(HeartbeatExtension heartbeatExtension) { }

	public static byte[] CreateMaxFragmentLengthExtension(byte maxFragmentLength) { }

	public static byte[] CreatePaddingExtension(int dataLength) { }

	public static byte[] CreateServerNameExtension(ServerNameList serverNameList) { }

	public static byte[] CreateStatusRequestExtension(CertificateStatusRequest statusRequest) { }

	public static byte[] CreateTruncatedHMacExtension() { }

	public static IDictionary EnsureExtensionsInitialised(IDictionary extensions) { }

	public static HeartbeatExtension GetHeartbeatExtension(IDictionary extensions) { }

	public static short GetMaxFragmentLengthExtension(IDictionary extensions) { }

	public static int GetPaddingExtension(IDictionary extensions) { }

	public static ServerNameList GetServerNameExtension(IDictionary extensions) { }

	public static CertificateStatusRequest GetStatusRequestExtension(IDictionary extensions) { }

	public static bool HasEncryptThenMacExtension(IDictionary extensions) { }

	public static bool HasExtendedMasterSecretExtension(IDictionary extensions) { }

	public static bool HasTruncatedHMacExtension(IDictionary extensions) { }

	private static bool ReadEmptyExtensionData(byte[] extensionData) { }

	public static bool ReadEncryptThenMacExtension(byte[] extensionData) { }

	public static bool ReadExtendedMasterSecretExtension(byte[] extensionData) { }

	public static HeartbeatExtension ReadHeartbeatExtension(byte[] extensionData) { }

	public static short ReadMaxFragmentLengthExtension(byte[] extensionData) { }

	public static int ReadPaddingExtension(byte[] extensionData) { }

	public static ServerNameList ReadServerNameExtension(byte[] extensionData) { }

	public static CertificateStatusRequest ReadStatusRequestExtension(byte[] extensionData) { }

	public static bool ReadTruncatedHMacExtension(byte[] extensionData) { }

}
