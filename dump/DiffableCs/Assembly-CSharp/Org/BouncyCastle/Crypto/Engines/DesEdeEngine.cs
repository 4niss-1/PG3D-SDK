namespace Org.BouncyCastle.Crypto.Engines;

public class DesEdeEngine : DesEngine
{
	private int[] workingKey1; //Field offset: 0x18
	private int[] workingKey2; //Field offset: 0x20
	private int[] workingKey3; //Field offset: 0x28
	private bool forEncryption; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public DesEdeEngine() { }

	public override string get_AlgorithmName() { }

	public override int GetBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public override void Reset() { }

}
