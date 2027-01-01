namespace CubicId.Sdk.SecureStorage;

public sealed class AesFacade
{
	private readonly SymmetricAlgorithm _aes; //Field offset: 0x10

	public AesFacade(byte[] masterKey) { }

	public byte[] Decrypt(byte[] ciphertext) { }

	public byte[] Encrypt(byte[] plaintext, bool predictCapacity = false) { }

}
