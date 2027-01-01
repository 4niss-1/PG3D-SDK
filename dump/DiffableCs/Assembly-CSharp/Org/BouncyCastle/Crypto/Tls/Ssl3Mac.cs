namespace Org.BouncyCastle.Crypto.Tls;

public class Ssl3Mac : IMac
{
	private const byte IPAD_BYTE; //Field offset: 0x0
	private const byte OPAD_BYTE; //Field offset: 0x0
	internal static readonly byte[] IPAD; //Field offset: 0x0
	internal static readonly byte[] OPAD; //Field offset: 0x8
	private readonly IDigest digest; //Field offset: 0x10
	private readonly int padLength; //Field offset: 0x18
	private byte[] secret; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	private static Ssl3Mac() { }

	public Ssl3Mac(IDigest digest) { }

	public virtual void BlockUpdate(byte[] input, int inOff, int len) { }

	public virtual int DoFinal(byte[] output, int outOff) { }

	private static byte[] GenPad(byte b, int count) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetMacSize() { }

	public virtual void Init(ICipherParameters parameters) { }

	public virtual void Reset() { }

	public virtual void Update(byte input) { }

}
