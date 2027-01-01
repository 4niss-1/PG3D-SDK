namespace System;

public sealed class CharEnumerator : IEnumerator, IEnumerator<char>, IDisposable, ICloneable
{
	private string _str; //Field offset: 0x10
	private int _index; //Field offset: 0x18
	private char _currentElement; //Field offset: 0x1C

	public char Current
	{
		 get { } //Length: 194
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 216
	}

	internal CharEnumerator(string str) { }

	internal CharEnumerator() { }

	public object Clone() { }

	public void Dispose() { }

	public char get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}
