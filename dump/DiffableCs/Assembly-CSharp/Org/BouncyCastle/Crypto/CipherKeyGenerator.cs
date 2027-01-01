namespace Org.BouncyCastle.Crypto;

public class CipherKeyGenerator
{
	protected internal SecureRandom random; //Field offset: 0x10
	protected internal int strength; //Field offset: 0x18
	private bool uninitialised; //Field offset: 0x1C
	private int defaultStrength; //Field offset: 0x20

	public int DefaultStrength
	{
		 get { } //Length: 4
	}

	public CipherKeyGenerator() { }

	internal CipherKeyGenerator(int defaultStrength) { }

	protected virtual byte[] engineGenerateKey() { }

	protected virtual void engineInit(KeyGenerationParameters parameters) { }

	public byte[] GenerateKey() { }

	public int get_DefaultStrength() { }

	public void Init(KeyGenerationParameters parameters) { }

}
