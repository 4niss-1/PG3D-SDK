namespace Org.BouncyCastle.Crypto.Tls;

public sealed class SessionParameters
{
	public sealed class Builder
	{
		private int mCipherSuite; //Field offset: 0x10
		private short mCompressionAlgorithm; //Field offset: 0x14
		private byte[] mMasterSecret; //Field offset: 0x18
		private Certificate mPeerCertificate; //Field offset: 0x20
		private byte[] mPskIdentity; //Field offset: 0x28
		private byte[] mSrpIdentity; //Field offset: 0x30
		private byte[] mEncodedServerExtensions; //Field offset: 0x38

		public Builder() { }

		public SessionParameters Build() { }

		public Builder SetCipherSuite(int cipherSuite) { }

		public Builder SetCompressionAlgorithm(byte compressionAlgorithm) { }

		public Builder SetMasterSecret(byte[] masterSecret) { }

		public Builder SetPeerCertificate(Certificate peerCertificate) { }

		public Builder SetPskIdentity(byte[] pskIdentity) { }

		public Builder SetServerExtensions(IDictionary serverExtensions) { }

		public Builder SetSrpIdentity(byte[] srpIdentity) { }

		private void Validate(bool condition, string parameter) { }

	}

	private int mCipherSuite; //Field offset: 0x10
	private byte mCompressionAlgorithm; //Field offset: 0x14
	private byte[] mMasterSecret; //Field offset: 0x18
	private Certificate mPeerCertificate; //Field offset: 0x20
	private byte[] mPskIdentity; //Field offset: 0x28
	private byte[] mSrpIdentity; //Field offset: 0x30
	private byte[] mEncodedServerExtensions; //Field offset: 0x38

	public int CipherSuite
	{
		 get { } //Length: 4
	}

	public byte CompressionAlgorithm
	{
		 get { } //Length: 5
	}

	public byte[] MasterSecret
	{
		 get { } //Length: 5
	}

	public Certificate PeerCertificate
	{
		 get { } //Length: 5
	}

	public byte[] PskIdentity
	{
		 get { } //Length: 5
	}

	public byte[] SrpIdentity
	{
		 get { } //Length: 5
	}

	private SessionParameters(int cipherSuite, byte compressionAlgorithm, byte[] masterSecret, Certificate peerCertificate, byte[] pskIdentity, byte[] srpIdentity, byte[] encodedServerExtensions) { }

	public void Clear() { }

	public SessionParameters Copy() { }

	public int get_CipherSuite() { }

	public byte get_CompressionAlgorithm() { }

	public byte[] get_MasterSecret() { }

	public Certificate get_PeerCertificate() { }

	public byte[] get_PskIdentity() { }

	public byte[] get_SrpIdentity() { }

	public IDictionary ReadServerExtensions() { }

}
