namespace Org.BouncyCastle.Crypto.Tls;

internal class DeferredHash : TlsHandshakeHash, IDigest
{
	protected const int BUFFERING_HASH_LIMIT; //Field offset: 0x0
	protected TlsContext mContext; //Field offset: 0x10
	private DigestInputBuffer mBuf; //Field offset: 0x18
	private IDictionary mHashes; //Field offset: 0x20
	private int mPrfHashAlgorithm; //Field offset: 0x28

	public virtual string AlgorithmName
	{
		 get { } //Length: 78
	}

	internal DeferredHash() { }

	private DeferredHash(byte prfHashAlgorithm, IDigest prfHash) { }

	public virtual void BlockUpdate(byte[] input, int inOff, int len) { }

	protected virtual void CheckStopBuffering() { }

	protected virtual void CheckTrackingHash(byte hashAlgorithm) { }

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

	public virtual TlsHandshakeHash StopTracking() { }

	public virtual void TrackHashAlgorithm(byte hashAlgorithm) { }

	public virtual void Update(byte input) { }

}
