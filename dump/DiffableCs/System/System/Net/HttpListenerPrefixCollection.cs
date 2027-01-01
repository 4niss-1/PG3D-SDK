namespace System.Net;

public class HttpListenerPrefixCollection : ICollection<string>, IEnumerable<string>, IEnumerable
{
	private List<string> prefixes; //Field offset: 0x10
	private HttpListener listener; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 60
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	internal HttpListenerPrefixCollection(HttpListener listener) { }

	internal HttpListenerPrefixCollection() { }

	public void Add(string uriPrefix) { }

	public void Clear() { }

	public bool Contains(string uriPrefix) { }

	public void CopyTo(string[] array, int offset) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public IEnumerator<string> GetEnumerator() { }

	public bool Remove(string uriPrefix) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
