namespace Org.BouncyCastle.Crypto.Generators;

public class DHBasicKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
	private DHKeyGenerationParameters param; //Field offset: 0x10

	public DHBasicKeyPairGenerator() { }

	public virtual AsymmetricCipherKeyPair GenerateKeyPair() { }

	public virtual void Init(KeyGenerationParameters parameters) { }

}
