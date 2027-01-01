namespace Org.BouncyCastle.Crypto.Engines;

public class Salsa20Engine : IStreamCipher
{
	public static readonly int DEFAULT_ROUNDS; //Field offset: 0x0
	private const int StateSize; //Field offset: 0x0
	private static readonly uint[] TAU_SIGMA; //Field offset: 0x8
	[Obsolete]
	protected static readonly byte[] sigma; //Field offset: 0x10
	[Obsolete]
	protected static readonly byte[] tau; //Field offset: 0x18
	protected int rounds; //Field offset: 0x10
	private int index; //Field offset: 0x14
	internal uint[] engineState; //Field offset: 0x18
	internal uint[] x; //Field offset: 0x20
	private byte[] keyStream; //Field offset: 0x28
	private bool initialised; //Field offset: 0x30
	private uint cW0; //Field offset: 0x34
	private uint cW1; //Field offset: 0x38
	private uint cW2; //Field offset: 0x3C

	public virtual string AlgorithmName
	{
		 get { } //Length: 188
	}

	protected virtual int NonceSize
	{
		 get { } //Length: 6
	}

	private static Salsa20Engine() { }

	public Salsa20Engine() { }

	public Salsa20Engine(int rounds) { }

	protected virtual void AdvanceCounter() { }

	protected virtual void GenerateKeyStream(byte[] output) { }

	public virtual string get_AlgorithmName() { }

	protected virtual int get_NonceSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	private bool LimitExceeded() { }

	private bool LimitExceeded(uint len) { }

	internal void PackTauOrSigma(int keyLength, uint[] state, int stateOffset) { }

	public virtual void ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff) { }

	internal static uint R(uint x, int y) { }

	public virtual void Reset() { }

	protected virtual void ResetCounter() { }

	private void ResetLimitCounter() { }

	public virtual byte ReturnByte(byte input) { }

	internal static void SalsaCore(int rounds, uint[] input, uint[] x) { }

	protected virtual void SetKey(byte[] keyBytes, byte[] ivBytes) { }

}
