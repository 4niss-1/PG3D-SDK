namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsCipher
{

	public byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len) { }

	public byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len) { }

	public int GetPlaintextLimit(int ciphertextLimit) { }

}
