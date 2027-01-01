namespace Org.BouncyCastle.Crypto;

public interface IXof : IDigest
{

	public int DoFinal(byte[] output, int outOff, int outLen) { }

	public int DoOutput(byte[] output, int outOff, int outLen) { }

}
