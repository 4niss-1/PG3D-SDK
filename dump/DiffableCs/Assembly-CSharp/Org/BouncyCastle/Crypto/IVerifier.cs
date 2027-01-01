namespace Org.BouncyCastle.Crypto;

public interface IVerifier
{

	public bool IsVerified(byte[] data) { }

	public bool IsVerified(byte[] source, int off, int length) { }

}
