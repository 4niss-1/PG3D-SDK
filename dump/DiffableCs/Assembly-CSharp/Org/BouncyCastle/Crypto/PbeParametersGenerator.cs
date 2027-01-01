namespace Org.BouncyCastle.Crypto;

public abstract class PbeParametersGenerator
{
	protected byte[] mPassword; //Field offset: 0x10
	protected byte[] mSalt; //Field offset: 0x18
	protected int mIterationCount; //Field offset: 0x20

	public virtual int IterationCount
	{
		 get { } //Length: 4
	}

	public virtual byte[] Password
	{
		 get { } //Length: 11
	}

	public virtual byte[] Salt
	{
		 get { } //Length: 11
	}

	protected PbeParametersGenerator() { }

	public abstract ICipherParameters GenerateDerivedMacParameters(int keySize) { }

	public abstract ICipherParameters GenerateDerivedParameters(string algorithm, int keySize, int ivSize) { }

	[Obsolete("Use version with 'algorithm' parameter")]
	public abstract ICipherParameters GenerateDerivedParameters(int keySize, int ivSize) { }

	[Obsolete("Use version with 'algorithm' parameter")]
	public abstract ICipherParameters GenerateDerivedParameters(int keySize) { }

	public abstract ICipherParameters GenerateDerivedParameters(string algorithm, int keySize) { }

	public virtual int get_IterationCount() { }

	public virtual byte[] get_Password() { }

	public virtual byte[] get_Salt() { }

	[Obsolete("Use 'Password' property")]
	public byte[] GetPassword() { }

	[Obsolete("Use 'Salt' property")]
	public byte[] GetSalt() { }

	public virtual void Init(byte[] password, byte[] salt, int iterationCount) { }

	public static byte[] Pkcs12PasswordToBytes(char[] password) { }

	public static byte[] Pkcs12PasswordToBytes(char[] password, bool wrongPkcs12Zero) { }

	public static byte[] Pkcs5PasswordToBytes(char[] password) { }

	[Obsolete("Use version taking 'char[]' instead")]
	public static byte[] Pkcs5PasswordToBytes(string password) { }

	public static byte[] Pkcs5PasswordToUtf8Bytes(char[] password) { }

	[Obsolete("Use version taking 'char[]' instead")]
	public static byte[] Pkcs5PasswordToUtf8Bytes(string password) { }

}
