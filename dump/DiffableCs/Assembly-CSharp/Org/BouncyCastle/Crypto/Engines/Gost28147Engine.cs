namespace Org.BouncyCastle.Crypto.Engines;

public class Gost28147Engine : IBlockCipher
{
	private const int BlockSize; //Field offset: 0x0
	private static readonly byte[] Sbox_Default; //Field offset: 0x0
	private static readonly byte[] ESbox_Test; //Field offset: 0x8
	private static readonly byte[] ESbox_A; //Field offset: 0x10
	private static readonly byte[] ESbox_B; //Field offset: 0x18
	private static readonly byte[] ESbox_C; //Field offset: 0x20
	private static readonly byte[] ESbox_D; //Field offset: 0x28
	private static readonly byte[] DSbox_Test; //Field offset: 0x30
	private static readonly byte[] DSbox_A; //Field offset: 0x38
	private static readonly IDictionary sBoxes; //Field offset: 0x40
	private int[] workingKey; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private byte[] S; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static Gost28147Engine() { }

	public Gost28147Engine() { }

	private static void AddSBox(string sBoxName, byte[] sBox) { }

	private static int bytesToint(byte[] inBytes, int inOff) { }

	private int[] generateWorkingKey(bool forEncryption, byte[] userKey) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	public static byte[] GetSBox(string sBoxName) { }

	private int Gost28147_mainStep(int n1, int key) { }

	private void Gost28147Func(int[] workingKey, byte[] inBytes, int inOff, byte[] outBytes, int outOff) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	private static void intTobytes(int num, byte[] outBytes, int outOff) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

}
