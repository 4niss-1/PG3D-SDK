namespace Org.BouncyCastle.Crypto;

public interface IBlockResult
{

	public byte[] Collect() { }

	public int Collect(byte[] destination, int offset) { }

}
