namespace Org.BouncyCastle.Crypto.Tls;

public class SecurityParameters
{
	internal int entity; //Field offset: 0x10
	internal int cipherSuite; //Field offset: 0x14
	internal byte compressionAlgorithm; //Field offset: 0x18
	internal int prfAlgorithm; //Field offset: 0x1C
	internal int verifyDataLength; //Field offset: 0x20
	internal byte[] masterSecret; //Field offset: 0x28
	internal byte[] clientRandom; //Field offset: 0x30
	internal byte[] serverRandom; //Field offset: 0x38
	internal byte[] sessionHash; //Field offset: 0x40
	internal byte[] pskIdentity; //Field offset: 0x48
	internal byte[] srpIdentity; //Field offset: 0x50
	internal short maxFragmentLength; //Field offset: 0x58
	internal bool truncatedHMac; //Field offset: 0x5A
	internal bool encryptThenMac; //Field offset: 0x5B
	internal bool extendedMasterSecret; //Field offset: 0x5C

	public virtual int CipherSuite
	{
		 get { } //Length: 4
	}

	public virtual byte[] ClientRandom
	{
		 get { } //Length: 5
	}

	public byte CompressionAlgorithm
	{
		 get { } //Length: 5
	}

	public virtual int Entity
	{
		 get { } //Length: 4
	}

	public virtual byte[] MasterSecret
	{
		 get { } //Length: 5
	}

	public virtual int PrfAlgorithm
	{
		 get { } //Length: 4
	}

	public virtual byte[] PskIdentity
	{
		 get { } //Length: 5
	}

	public virtual byte[] ServerRandom
	{
		 get { } //Length: 5
	}

	public virtual byte[] SessionHash
	{
		 get { } //Length: 5
	}

	public virtual byte[] SrpIdentity
	{
		 get { } //Length: 5
	}

	public virtual int VerifyDataLength
	{
		 get { } //Length: 4
	}

	public SecurityParameters() { }

	internal virtual void Clear() { }

	public virtual int get_CipherSuite() { }

	public virtual byte[] get_ClientRandom() { }

	public byte get_CompressionAlgorithm() { }

	public virtual int get_Entity() { }

	public virtual byte[] get_MasterSecret() { }

	public virtual int get_PrfAlgorithm() { }

	public virtual byte[] get_PskIdentity() { }

	public virtual byte[] get_ServerRandom() { }

	public virtual byte[] get_SessionHash() { }

	public virtual byte[] get_SrpIdentity() { }

	public virtual int get_VerifyDataLength() { }

}
