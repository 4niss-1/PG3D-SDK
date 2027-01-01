namespace Org.BouncyCastle.Crypto.Digests;

public class KeccakDigest : IDigest, IMemoable
{
	private static readonly ulong[] KeccakRoundConstants; //Field offset: 0x0
	private static readonly int[] KeccakRhoOffsets; //Field offset: 0x8
	protected byte[] state; //Field offset: 0x10
	protected byte[] dataQueue; //Field offset: 0x18
	protected int rate; //Field offset: 0x20
	protected int bitsInQueue; //Field offset: 0x24
	protected int fixedOutputLength; //Field offset: 0x28
	protected bool squeezing; //Field offset: 0x2C
	protected int bitsAvailableForSqueezing; //Field offset: 0x30
	protected byte[] chunk; //Field offset: 0x38
	protected byte[] oneByte; //Field offset: 0x40
	private ulong[] C; //Field offset: 0x48
	private ulong[] tempA; //Field offset: 0x50
	private ulong[] chiC; //Field offset: 0x58

	public virtual string AlgorithmName
	{
		 get { } //Length: 71
	}

	private static KeccakDigest() { }

	public KeccakDigest(KeccakDigest source) { }

	public KeccakDigest(int bitLength) { }

	public KeccakDigest() { }

	protected virtual void Absorb(byte[] data, int off, long databitlen) { }

	private void AbsorbQueue() { }

	public virtual void BlockUpdate(byte[] input, int inOff, int len) { }

	private void Chi(ulong[] A) { }

	private void ClearDataQueueSection(int off, int len) { }

	public virtual IMemoable Copy() { }

	private void CopyIn(KeccakDigest source) { }

	public virtual int DoFinal(byte[] output, int outOff) { }

	protected virtual int DoFinal(byte[] output, int outOff, byte partialByte, int partialBits) { }

	private static void FromBytesToWords(ulong[] stateAsWords, byte[] state) { }

	private static void FromWordsToBytes(byte[] state, ulong[] stateAsWords) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetByteLength() { }

	public virtual int GetDigestSize() { }

	private void Init(int bitLength) { }

	private void InitSponge(int rate, int capacity) { }

	private static void Iota(ulong[] A, int indexRound) { }

	private void KeccakAbsorb(byte[] byteState, byte[] data, int dataInBytes) { }

	private void KeccakExtract(byte[] byteState, byte[] data, int laneCount) { }

	private void KeccakExtract1024bits(byte[] byteState, byte[] data) { }

	private static int[] KeccakInitializeRhoOffsets() { }

	private static ulong[] KeccakInitializeRoundConstants() { }

	private void KeccakPermutation(byte[] state) { }

	private void KeccakPermutationAfterXor(byte[] state, byte[] data, int dataLengthInBytes) { }

	private void KeccakPermutationOnWords(ulong[] state) { }

	private void PadAndSwitchToSqueezingPhase() { }

	private void Pi(ulong[] A) { }

	public virtual void Reset(IMemoable other) { }

	public virtual void Reset() { }

	private void Rho(ulong[] A) { }

	protected virtual void Squeeze(byte[] output, int offset, long outputLength) { }

	private void Theta(ulong[] A) { }

	public virtual void Update(byte input) { }

}
