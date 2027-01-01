namespace Org.BouncyCastle.Crypto.Modes.Gcm;

public interface IGcmExponentiator
{

	public void ExponentiateX(long pow, byte[] output) { }

	public void Init(byte[] x) { }

}
