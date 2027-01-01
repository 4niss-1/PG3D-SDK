namespace System.Security.Cryptography;

public sealed class OidEnumerator : IEnumerator
{
	private readonly OidCollection _oids; //Field offset: 0x10
	private int _current; //Field offset: 0x18

	public Oid Current
	{
		 get { } //Length: 88
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 88
	}

	internal OidEnumerator(OidCollection oids) { }

	public Oid get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}
