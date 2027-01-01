namespace ExitGames.Client.Photon.EncryptorManaged;

public class Decryptor : CryptoBase
{
	private readonly byte[] IV; //Field offset: 0x20
	private readonly byte[] readBuffer; //Field offset: 0x28

	public Decryptor() { }

	public bool CheckHMAC(byte[] data, int len) { }

	public byte[] DecryptBufferWithIV(byte[] data, int offset, int len, out int outLen) { }

}
