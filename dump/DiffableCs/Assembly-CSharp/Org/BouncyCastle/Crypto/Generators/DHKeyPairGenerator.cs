namespace Org.BouncyCastle.Crypto.Generators;

public class DHKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
	private DHKeyGenerationParameters param; //Field offset: 0x10

	public DHKeyPairGenerator() { }

	public virtual AsymmetricCipherKeyPair GenerateKeyPair() { }

	public virtual void Init(KeyGenerationParameters parameters) { }

}
