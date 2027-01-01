namespace Org.BouncyCastle.Crypto.Engines;

public abstract class SerpentEngineBase : IBlockCipher
{
	protected static readonly int BlockSize; //Field offset: 0x0
	internal const int ROUNDS; //Field offset: 0x0
	internal const int PHI; //Field offset: 0x0
	protected bool encrypting; //Field offset: 0x10
	protected int[] wKey; //Field offset: 0x18
	protected int X0; //Field offset: 0x20
	protected int X1; //Field offset: 0x24
	protected int X2; //Field offset: 0x28
	protected int X3; //Field offset: 0x2C

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static SerpentEngineBase() { }

	protected SerpentEngineBase() { }

	protected abstract void DecryptBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	protected abstract void EncryptBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	protected void Ib0(int a, int b, int c, int d) { }

	protected void Ib1(int a, int b, int c, int d) { }

	protected void Ib2(int a, int b, int c, int d) { }

	protected void Ib3(int a, int b, int c, int d) { }

	protected void Ib4(int a, int b, int c, int d) { }

	protected void Ib5(int a, int b, int c, int d) { }

	protected void Ib6(int a, int b, int c, int d) { }

	protected void Ib7(int a, int b, int c, int d) { }

	public virtual void Init(bool encrypting, ICipherParameters parameters) { }

	protected void InverseLT() { }

	protected void LT() { }

	protected abstract int[] MakeWorkingKey(byte[] key) { }

	public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

	protected static int RotateLeft(int x, int bits) { }

	private static int RotateRight(int x, int bits) { }

	protected void Sb0(int a, int b, int c, int d) { }

	protected void Sb1(int a, int b, int c, int d) { }

	protected void Sb2(int a, int b, int c, int d) { }

	protected void Sb3(int a, int b, int c, int d) { }

	protected void Sb4(int a, int b, int c, int d) { }

	protected void Sb5(int a, int b, int c, int d) { }

	protected void Sb6(int a, int b, int c, int d) { }

	protected void Sb7(int a, int b, int c, int d) { }

}
