namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DictionaryEnumerator`2 : IDictionaryEnumerator, IEnumerator
{
	private readonly IEnumerator<KeyValuePair<TKey, TValue>> _inner; //Field offset: 0x0

	public object Current
	{
		 get { } //Length: 111
	}

	public DictionaryEntry Entry
	{
		 get { } //Length: 418
	}

	public object Key
	{
		 get { } //Length: 170
	}

	[Nullable(2)]
	public object Value
	{
		[NullableContext(2)]
		 get { } //Length: 171
	}

	internal DictionaryEnumerator`2(IEnumerator<KeyValuePair<TKey, TValue>> inner) { }

	public object get_Current() { }

	public DictionaryEntry get_Entry() { }

	public object get_Key() { }

	[NullableContext(2)]
	public object get_Value() { }

	public bool MoveNext() { }

	public void Reset() { }

}
