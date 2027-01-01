namespace Org.BouncyCastle.Utilities.Collections;

public sealed class EmptyEnumerator : IEnumerator
{
	public static readonly IEnumerator Instance; //Field offset: 0x0

	public object Current
	{
		 get { } //Length: 78
	}

	private static EmptyEnumerator() { }

	private EmptyEnumerator() { }

	public object get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

}
