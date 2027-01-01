namespace Org.BouncyCastle.Crypto.Tls;

internal class CombinedHash : TlsHandshakeHash, IDigest
{
	protected TlsContext mContext; //Field offset: 0x10
	protected IDigest mMd5; //Field offset: 0x18
	protected IDigest mSha1; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 139
	}

	internal CombinedHash() { }

	internal CombinedHash(CombinedHash t) { }

	public virtual void BlockUpdate(byte[] input, int inOff, int len) { }

	public virtual int DoFinal(byte[] output, int outOff) { }

	public virtual IDigest ForkPrfHash() { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetByteLength() { }

	public virtual int GetDigestSize() { }

	public virtual byte[] GetFinalHash(byte hashAlgorithm) { }

	public virtual void Init(TlsContext context) { }

	public virtual TlsHandshakeHash NotifyPrfDetermined() { }

	public virtual void Reset() { }

	public virtual void SealHashAlgorithms() { }

	protected virtual void Ssl3Complete(IDigest d, byte[] ipad, byte[] opad, int padLength) { }

	public virtual TlsHandshakeHash StopTracking() { }

	public virtual void TrackHashAlgorithm(byte hashAlgorithm) { }

	public virtual void Update(byte input) { }

}
