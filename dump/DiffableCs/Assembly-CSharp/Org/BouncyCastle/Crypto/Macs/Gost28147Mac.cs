namespace Org.BouncyCastle.Crypto.Macs;

public class Gost28147Mac : IMac
{
	private const int blockSize; //Field offset: 0x0
	private const int macSize; //Field offset: 0x0
	private int bufOff; //Field offset: 0x10
	private byte[] buf; //Field offset: 0x18
	private byte[] mac; //Field offset: 0x20
	private bool firstStep; //Field offset: 0x28
	private int[] workingKey; //Field offset: 0x30
	private byte[] S; //Field offset: 0x38

	public string AlgorithmName
	{
		 get { } //Length: 44
	}

	public Gost28147Mac() { }

	public void BlockUpdate(byte[] input, int inOff, int len) { }

	private static int bytesToint(byte[] input, int inOff) { }

	private static byte[] CM5func(byte[] buf, int bufOff, byte[] mac) { }

	public int DoFinal(byte[] output, int outOff) { }

	private static int[] generateWorkingKey(byte[] userKey) { }

	public string get_AlgorithmName() { }

	public int GetMacSize() { }

	private int gost28147_mainStep(int n1, int key) { }

	private void gost28147MacFunc(int[] workingKey, byte[] input, int inOff, byte[] output, int outOff) { }

	public void Init(ICipherParameters parameters) { }

	private static void intTobytes(int num, byte[] output, int outOff) { }

	public void Reset() { }

	public void Update(byte input) { }

}
