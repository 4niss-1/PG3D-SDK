namespace Org.BouncyCastle.Crypto.Prng;

public class DigestRandomGenerator : IRandomGenerator
{
	private const long CYCLE_COUNT; //Field offset: 0x0
	private long stateCounter; //Field offset: 0x10
	private long seedCounter; //Field offset: 0x18
	private IDigest digest; //Field offset: 0x20
	private byte[] state; //Field offset: 0x28
	private byte[] seed; //Field offset: 0x30

	public DigestRandomGenerator(IDigest digest) { }

	public void AddSeedMaterial(byte[] inSeed) { }

	public void AddSeedMaterial(long rSeed) { }

	private void CycleSeed() { }

	private void DigestAddCounter(long seedVal) { }

	private void DigestDoFinal(byte[] result) { }

	private void DigestUpdate(byte[] inSeed) { }

	private void GenerateState() { }

	public void NextBytes(byte[] bytes) { }

	public void NextBytes(byte[] bytes, int start, int len) { }

}
