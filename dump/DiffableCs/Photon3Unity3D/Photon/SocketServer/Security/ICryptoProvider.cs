namespace Photon.SocketServer.Security;

internal interface ICryptoProvider : IDisposable
{

	public byte[] PublicKey
	{
		 get { } //Length: 0
	}

	public byte[] Decrypt(byte[] data, int offset, int count) { }

	public void DeriveSharedKey(byte[] otherPartyPublicKey) { }

	public byte[] Encrypt(byte[] data, int offset, int count) { }

	public byte[] get_PublicKey() { }

}
