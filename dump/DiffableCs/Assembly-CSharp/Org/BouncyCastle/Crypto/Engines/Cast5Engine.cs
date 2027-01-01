namespace Org.BouncyCastle.Crypto.Engines;

public class Cast5Engine : IBlockCipher
{
	internal static readonly uint[] S1; //Field offset: 0x0
	private const int BLOCK_SIZE; //Field offset: 0x0
	internal static readonly uint[] S2; //Field offset: 0x8
	internal static readonly uint[] S3; //Field offset: 0x10
	internal static readonly uint[] S4; //Field offset: 0x18
	internal static readonly uint[] S5; //Field offset: 0x20
	internal static readonly uint[] S6; //Field offset: 0x28
	internal static readonly uint[] S7; //Field offset: 0x30
	internal static readonly uint[] S8; //Field offset: 0x38
	internal static readonly int MAX_ROUNDS; //Field offset: 0x40
	internal static readonly int RED_ROUNDS; //Field offset: 0x44
	private int[] _Kr; //Field offset: 0x10
	private uint[] _Km; //Field offset: 0x18
	private bool _encrypting; //Field offset: 0x20
	private byte[] _workingKey; //Field offset: 0x28
	private int _rounds; //Field offset: 0x30

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static Cast5Engine() { }

	public Cast5Engine() { }

	internal static void Bits32ToInts(uint inData, int[] b, int offset) { }

	internal void CAST_Decipher(uint L16, uint R16, uint[] result) { }

	internal void CAST_Encipher(uint L0, uint R0, uint[] result) { }

	internal virtual int DecryptBlock(byte[] src, int srcIndex, byte[] dst, int dstIndex) { }

	internal virtual int EncryptBlock(byte[] src, int srcIndex, byte[] dst, int dstIndex) { }

	internal static uint F1(uint D, uint Kmi, int Kri) { }

	internal static uint F2(uint D, uint Kmi, int Kri) { }

	internal static uint F3(uint D, uint Kmi, int Kri) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	internal static uint IntsTo32bits(int[] b, int i) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

	internal virtual void SetKey(byte[] key) { }

}
