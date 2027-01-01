namespace Org.BouncyCastle.Crypto.Engines;

public sealed class SerpentEngine : SerpentEngineBase
{

	public SerpentEngine() { }

	protected override void DecryptBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	protected override void EncryptBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	protected override int[] MakeWorkingKey(byte[] key) { }

}
