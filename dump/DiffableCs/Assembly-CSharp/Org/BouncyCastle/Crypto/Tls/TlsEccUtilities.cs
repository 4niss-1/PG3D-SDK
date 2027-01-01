namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsEccUtilities
{
	private static readonly string[] CurveNames; //Field offset: 0x0

	private static TlsEccUtilities() { }

	protected TlsEccUtilities() { }

	public static void AddSupportedEllipticCurvesExtension(IDictionary extensions, int[] namedCurves) { }

	public static void AddSupportedPointFormatsExtension(IDictionary extensions, byte[] ecPointFormats) { }

	public static bool AreOnSameCurve(ECDomainParameters a, ECDomainParameters b) { }

	public static byte[] CalculateECDHBasicAgreement(ECPublicKeyParameters publicKey, ECPrivateKeyParameters privateKey) { }

	private static void CheckNamedCurve(int[] namedCurves, int namedCurve) { }

	public static bool ContainsEccCipherSuites(int[] cipherSuites) { }

	public static byte[] CreateSupportedEllipticCurvesExtension(int[] namedCurves) { }

	public static byte[] CreateSupportedPointFormatsExtension(byte[] ecPointFormats) { }

	public static BigInteger DeserializeECFieldElement(int fieldSize, byte[] encoding) { }

	public static ECPoint DeserializeECPoint(byte[] ecPointFormats, ECCurve curve, byte[] encoding) { }

	public static ECPublicKeyParameters DeserializeECPublicKey(byte[] ecPointFormats, ECDomainParameters curve_params, byte[] encoding) { }

	public static AsymmetricCipherKeyPair GenerateECKeyPair(SecureRandom random, ECDomainParameters ecParams) { }

	public static ECPrivateKeyParameters GenerateEphemeralClientKeyExchange(SecureRandom random, byte[] ecPointFormats, ECDomainParameters ecParams, Stream output) { }

	internal static ECPrivateKeyParameters GenerateEphemeralServerKeyExchange(SecureRandom random, int[] namedCurves, byte[] ecPointFormats, Stream output) { }

	public static string GetNameOfNamedCurve(int namedCurve) { }

	public static ECDomainParameters GetParametersForNamedCurve(int namedCurve) { }

	public static int[] GetSupportedEllipticCurvesExtension(IDictionary extensions) { }

	public static byte[] GetSupportedPointFormatsExtension(IDictionary extensions) { }

	public static bool HasAnySupportedNamedCurves() { }

	public static bool IsCompressionPreferred(byte[] ecPointFormats, byte compressionFormat) { }

	public static bool IsEccCipherSuite(int cipherSuite) { }

	public static bool IsSupportedNamedCurve(int namedCurve) { }

	public static int ReadECExponent(int fieldSize, Stream input) { }

	public static BigInteger ReadECFieldElement(int fieldSize, Stream input) { }

	public static BigInteger ReadECParameter(Stream input) { }

	public static ECDomainParameters ReadECParameters(int[] namedCurves, byte[] ecPointFormats, Stream input) { }

	public static int[] ReadSupportedEllipticCurvesExtension(byte[] extensionData) { }

	public static byte[] ReadSupportedPointFormatsExtension(byte[] extensionData) { }

	public static byte[] SerializeECFieldElement(int fieldSize, BigInteger x) { }

	public static byte[] SerializeECPoint(byte[] ecPointFormats, ECPoint point) { }

	public static byte[] SerializeECPublicKey(byte[] ecPointFormats, ECPublicKeyParameters keyParameters) { }

	public static ECPublicKeyParameters ValidateECPublicKey(ECPublicKeyParameters key) { }

	public static void WriteECExponent(int k, Stream output) { }

	public static void WriteECFieldElement(ECFieldElement x, Stream output) { }

	public static void WriteECFieldElement(int fieldSize, BigInteger x, Stream output) { }

	public static void WriteECParameter(BigInteger x, Stream output) { }

	public static void WriteECPoint(byte[] ecPointFormats, ECPoint point, Stream output) { }

	public static void WriteExplicitECParameters(byte[] ecPointFormats, ECDomainParameters ecParameters, Stream output) { }

	public static void WriteNamedECParameters(int namedCurve, Stream output) { }

}
