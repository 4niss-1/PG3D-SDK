namespace Org.BouncyCastle.Crypto.Parameters;

public class AeadParameters : ICipherParameters
{
	private readonly byte[] associatedText; //Field offset: 0x10
	private readonly byte[] nonce; //Field offset: 0x18
	private readonly KeyParameter key; //Field offset: 0x20
	private readonly int macSize; //Field offset: 0x28

	public virtual KeyParameter Key
	{
		 get { } //Length: 5
	}

	public virtual int MacSize
	{
		 get { } //Length: 4
	}

	public AeadParameters(KeyParameter key, int macSize, byte[] nonce) { }

	public AeadParameters(KeyParameter key, int macSize, byte[] nonce, byte[] associatedText) { }

	public virtual KeyParameter get_Key() { }

	public virtual int get_MacSize() { }

	public virtual byte[] GetAssociatedText() { }

	public virtual byte[] GetNonce() { }

}
