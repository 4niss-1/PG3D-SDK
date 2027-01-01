namespace Org.BouncyCastle.Crypto.Modes.Gcm;

public sealed class Tables8kGcmMultiplier : IGcmMultiplier
{
	private byte[] H; //Field offset: 0x10
	private uint[][][] M; //Field offset: 0x18

	public Tables8kGcmMultiplier() { }

	public void Init(byte[] H) { }

	public void MultiplyH(byte[] x) { }

}
