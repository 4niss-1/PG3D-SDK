namespace Org.BouncyCastle.Crypto.Modes.Gcm;

public class Tables1kGcmExponentiator : IGcmExponentiator
{
	private IList lookupPowX2; //Field offset: 0x10

	public Tables1kGcmExponentiator() { }

	private void EnsureAvailable(int bit) { }

	public void ExponentiateX(long pow, byte[] output) { }

	public void Init(byte[] x) { }

}
