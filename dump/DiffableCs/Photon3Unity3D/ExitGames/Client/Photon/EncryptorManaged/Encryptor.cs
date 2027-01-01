namespace ExitGames.Client.Photon.EncryptorManaged;

public class Encryptor : CryptoBase
{
	private static readonly byte[] zeroBytes; //Field offset: 0x0

	private static Encryptor() { }

	public Encryptor() { }

	public void Encrypt(byte[] data, int len, byte[] output, ref int offset) { }

	public byte[] FinishHMAC(byte[] data, int offset, int count) { }

}
