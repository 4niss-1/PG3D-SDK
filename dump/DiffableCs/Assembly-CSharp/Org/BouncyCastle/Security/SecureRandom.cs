namespace Org.BouncyCastle.Security;

public class SecureRandom : Random
{
	private static long counter; //Field offset: 0x0
	private static readonly SecureRandom master; //Field offset: 0x8
	private static readonly double DoubleScale; //Field offset: 0x10
	protected readonly IRandomGenerator generator; //Field offset: 0x20

	private static SecureRandom Master
	{
		 get { } //Length: 79
	}

	private static SecureRandom() { }

	public SecureRandom(IRandomGenerator generator) { }

	[Obsolete("Use GetInstance/SetSeed instead")]
	public SecureRandom(byte[] seed) { }

	public SecureRandom() { }

	private static DigestRandomGenerator CreatePrng(string digestName, bool autoSeed) { }

	public virtual byte[] GenerateSeed(int length) { }

	private static SecureRandom get_Master() { }

	public static SecureRandom GetInstance(string algorithm) { }

	public static SecureRandom GetInstance(string algorithm, bool autoSeed) { }

	public static byte[] GetNextBytes(SecureRandom secureRandom, int length) { }

	[Obsolete("Call GenerateSeed() on a SecureRandom instance instead")]
	public static byte[] GetSeed(int length) { }

	public override int Next() { }

	public override int Next(int maxValue) { }

	public override int Next(int minValue, int maxValue) { }

	public override void NextBytes(byte[] buf) { }

	public virtual void NextBytes(byte[] buf, int off, int len) { }

	private static long NextCounterValue() { }

	public override double NextDouble() { }

	public virtual int NextInt() { }

	public virtual long NextLong() { }

	public virtual void SetSeed(byte[] seed) { }

	public virtual void SetSeed(long seed) { }

}
