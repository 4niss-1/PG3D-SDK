namespace Org.BouncyCastle.Crypto.Macs;

public class VmpcMac : IMac
{
	private byte g; //Field offset: 0x10
	private byte n; //Field offset: 0x11
	private byte[] P; //Field offset: 0x18
	private byte s; //Field offset: 0x20
	private byte[] T; //Field offset: 0x28
	private byte[] workingIV; //Field offset: 0x30
	private byte[] workingKey; //Field offset: 0x38
	private byte x1; //Field offset: 0x40
	private byte x2; //Field offset: 0x41
	private byte x3; //Field offset: 0x42
	private byte x4; //Field offset: 0x43

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public VmpcMac() { }

	public virtual void BlockUpdate(byte[] input, int inOff, int len) { }

	public virtual int DoFinal(byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetMacSize() { }

	public virtual void Init(ICipherParameters parameters) { }

	private void initKey(byte[] keyBytes, byte[] ivBytes) { }

	public virtual void Reset() { }

	public virtual void Update(byte input) { }

}
