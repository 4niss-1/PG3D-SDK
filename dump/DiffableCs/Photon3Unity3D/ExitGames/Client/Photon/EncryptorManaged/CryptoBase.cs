namespace ExitGames.Client.Photon.EncryptorManaged;

public class CryptoBase : IDisposable
{
	public const int BLOCK_SIZE; //Field offset: 0x0
	public const int IV_SIZE; //Field offset: 0x0
	public const int HMAC_SIZE; //Field offset: 0x0
	protected Aes encryptor; //Field offset: 0x10
	protected HMACSHA256 hmacsha256; //Field offset: 0x18

	public CryptoBase() { }

	public void Dispose() { }

	private void Dispose(bool dispose) { }

	protected override void Finalize() { }

	public void Init(byte[] encryptionSecret, byte[] hmacSecret) { }

}
