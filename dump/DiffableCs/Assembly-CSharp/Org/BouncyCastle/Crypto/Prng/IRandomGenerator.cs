namespace Org.BouncyCastle.Crypto.Prng;

public interface IRandomGenerator
{

	public void AddSeedMaterial(byte[] seed) { }

	public void AddSeedMaterial(long seed) { }

	public void NextBytes(byte[] bytes) { }

	public void NextBytes(byte[] bytes, int start, int len) { }

}
