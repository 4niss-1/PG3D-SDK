namespace Org.BouncyCastle.Crypto.Generators;

public class RsaKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
	private static readonly int[] SPECIAL_E_VALUES; //Field offset: 0x0
	protected const int DefaultTests; //Field offset: 0x0
	private static readonly int SPECIAL_E_HIGHEST; //Field offset: 0x8
	private static readonly int SPECIAL_E_BITS; //Field offset: 0xC
	protected static readonly BigInteger One; //Field offset: 0x10
	protected static readonly BigInteger DefaultPublicExponent; //Field offset: 0x18
	protected RsaKeyGenerationParameters parameters; //Field offset: 0x10

	private static RsaKeyPairGenerator() { }

	public RsaKeyPairGenerator() { }

	protected virtual BigInteger ChooseRandomPrime(int bitlength, BigInteger e) { }

	public virtual AsymmetricCipherKeyPair GenerateKeyPair() { }

	public virtual void Init(KeyGenerationParameters parameters) { }

}
