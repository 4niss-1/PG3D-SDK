namespace Org.BouncyCastle.Crypto.Tls;

public class TlsNullCompression : TlsCompression
{

	public TlsNullCompression() { }

	public virtual Stream Compress(Stream output) { }

	public virtual Stream Decompress(Stream output) { }

}
