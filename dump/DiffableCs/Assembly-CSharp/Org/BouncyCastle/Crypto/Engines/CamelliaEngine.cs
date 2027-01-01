namespace Org.BouncyCastle.Crypto.Engines;

public class CamelliaEngine : IBlockCipher
{
	private const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly uint[] SIGMA; //Field offset: 0x0
	private static readonly uint[] SBOX1_1110; //Field offset: 0x8
	private static readonly uint[] SBOX4_4404; //Field offset: 0x10
	private static readonly uint[] SBOX2_0222; //Field offset: 0x18
	private static readonly uint[] SBOX3_3033; //Field offset: 0x20
	private bool initialised; //Field offset: 0x10
	private bool _keyIs128; //Field offset: 0x11
	private uint[] subkey; //Field offset: 0x18
	private uint[] kw; //Field offset: 0x20
	private uint[] ke; //Field offset: 0x28
	private uint[] state; //Field offset: 0x30

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static CamelliaEngine() { }

	public CamelliaEngine() { }

	private static uint bytes2uint(byte[] src, int offset) { }

	private static void camelliaF2(uint[] s, uint[] skey, int keyoff) { }

	private static void camelliaFLs(uint[] s, uint[] fkey, int keyoff) { }

	private static void decroldq(int rot, uint[] ki, int ioff, uint[] ko, int ooff) { }

	private static void decroldqo32(int rot, uint[] ki, int ioff, uint[] ko, int ooff) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	private static uint leftRotate(uint x, int s) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	private int processBlock128(byte[] input, int inOff, byte[] output, int outOff) { }

	private int processBlock192or256(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

	private static uint rightRotate(uint x, int s) { }

	private static void roldq(int rot, uint[] ki, int ioff, uint[] ko, int ooff) { }

	private static void roldqo32(int rot, uint[] ki, int ioff, uint[] ko, int ooff) { }

	private void setKey(bool forEncryption, byte[] key) { }

	private static void uint2bytes(uint word, byte[] dst, int offset) { }

}
