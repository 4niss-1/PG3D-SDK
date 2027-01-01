namespace System.Xml;

internal class SecureStringHasher : IEqualityComparer<string>
{
	private delegate HashCodeOfStringDelegate
	{

		public HashCodeOfStringDelegate(object object, nint method) { }

		public virtual int Invoke(string s, int sLen, long additionalEntropy) { }

	}

	private static HashCodeOfStringDelegate hashCodeDelegate; //Field offset: 0x0
	private int hashCodeRandomizer; //Field offset: 0x10

	public SecureStringHasher() { }

	public bool Equals(string x, string y) { }

	public int GetHashCode(string key) { }

	private static HashCodeOfStringDelegate GetHashCodeDelegate() { }

	private static int GetHashCodeOfString(string key, int sLen, long additionalEntropy) { }

}
