namespace Org.BouncyCastle.Crypto.Engines;

public sealed class AesFastEngine : IBlockCipher
{
	private static readonly byte[] S; //Field offset: 0x0
	private const uint m5; //Field offset: 0x0
	private const uint m4; //Field offset: 0x0
	private const uint m3; //Field offset: 0x0
	private const uint m2; //Field offset: 0x0
	private const uint m1; //Field offset: 0x0
	private const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly byte[] Si; //Field offset: 0x8
	private static readonly byte[] rcon; //Field offset: 0x10
	private static readonly uint[] T0; //Field offset: 0x18
	private static readonly uint[] T1; //Field offset: 0x20
	private static readonly uint[] T2; //Field offset: 0x28
	private static readonly uint[] T3; //Field offset: 0x30
	private static readonly uint[] Tinv0; //Field offset: 0x38
	private static readonly uint[] Tinv1; //Field offset: 0x40
	private static readonly uint[] Tinv2; //Field offset: 0x48
	private static readonly uint[] Tinv3; //Field offset: 0x50
	private int ROUNDS; //Field offset: 0x10
	private uint[][] WorkingKey; //Field offset: 0x18
	private uint C0; //Field offset: 0x20
	private uint C1; //Field offset: 0x24
	private uint C2; //Field offset: 0x28
	private uint C3; //Field offset: 0x2C
	private bool forEncryption; //Field offset: 0x30

	public string AlgorithmName
	{
		 get { } //Length: 44
	}

	public bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static AesFastEngine() { }

	public AesFastEngine() { }

	private void DecryptBlock(uint[][] KW) { }

	private void EncryptBlock(uint[][] KW) { }

	private static uint FFmulX(uint x) { }

	private static uint FFmulX2(uint x) { }

	private uint[][] GenerateWorkingKey(byte[] key, bool forEncryption) { }

	public string get_AlgorithmName() { }

	public bool get_IsPartialBlockOkay() { }

	public int GetBlockSize() { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	private static uint Inv_Mcol(uint x) { }

	private void PackBlock(byte[] bytes, int off) { }

	public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public void Reset() { }

	private static uint Shift(uint r, int shift) { }

	private static uint SubWord(uint x) { }

	private void UnPackBlock(byte[] bytes, int off) { }

}
