namespace Org.BouncyCastle.Crypto.Generators;

public class Poly1305KeyGenerator : CipherKeyGenerator
{
	private const byte R_MASK_LOW_2; //Field offset: 0x0
	private const byte R_MASK_HIGH_4; //Field offset: 0x0

	public Poly1305KeyGenerator() { }

	public static void CheckKey(byte[] key) { }

	private static void CheckMask(byte b, byte mask) { }

	public static void Clamp(byte[] key) { }

	protected override byte[] engineGenerateKey() { }

	protected override void engineInit(KeyGenerationParameters param) { }

}
