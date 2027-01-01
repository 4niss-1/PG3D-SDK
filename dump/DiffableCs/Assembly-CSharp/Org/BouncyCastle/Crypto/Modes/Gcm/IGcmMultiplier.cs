namespace Org.BouncyCastle.Crypto.Modes.Gcm;

public interface IGcmMultiplier
{

	public void Init(byte[] H) { }

	public void MultiplyH(byte[] x) { }

}
