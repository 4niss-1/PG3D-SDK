namespace System.Net.Http.Headers;

public sealed class HttpHeaderValueCollection`1 : ICollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly List<T> list; //Field offset: 0x0
	private readonly HttpHeaders headers; //Field offset: 0x0
	private readonly HeaderInfo headerInfo; //Field offset: 0x0
	private List<string> invalidValues; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 26
	}

	internal List<string> InvalidValues
	{
		 get { } //Length: 5
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	internal HttpHeaderValueCollection`1(HttpHeaders headers, HeaderInfo headerInfo) { }

	public void Add(T item) { }

	internal void AddInvalidValue(string invalidValue) { }

	internal void AddRange(List<T> values) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	internal T Find(Predicate<T> predicate) { }

	public int get_Count() { }

	internal List<string> get_InvalidValues() { }

	public bool get_IsReadOnly() { }

	public IEnumerator<T> GetEnumerator() { }

	public bool Remove(T item) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

}
