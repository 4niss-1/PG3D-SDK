namespace Photon.SocketServer.Security;

internal class DiffieHellmanCryptoProvider : ICryptoProvider, IDisposable
{
	private static readonly BigInteger primeRoot; //Field offset: 0x0
	private readonly BigInteger prime; //Field offset: 0x10
	private readonly BigInteger secret; //Field offset: 0x18
	private readonly BigInteger publicKey; //Field offset: 0x20
	private Rijndael crypto; //Field offset: 0x28
	private byte[] sharedKey; //Field offset: 0x30

	public byte[] PublicKey
	{
		 get { } //Length: 29
	}

	private static DiffieHellmanCryptoProvider() { }

	public DiffieHellmanCryptoProvider() { }

	public DiffieHellmanCryptoProvider(byte[] sharedSecretHash) { }

	private BigInteger CalculatePublicKey() { }

	private BigInteger CalculateSharedKey(BigInteger otherPartyPublicKey) { }

	public byte[] Decrypt(byte[] data, int offset, int count) { }

	public void DeriveSharedKey(byte[] otherPartyPublicKey) { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	public byte[] Encrypt(byte[] data, int offset, int count) { }

	private BigInteger GenerateRandomSecret(int secretLength) { }

	public byte[] get_PublicKey() { }

}
