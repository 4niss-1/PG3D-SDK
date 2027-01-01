namespace WebSocketSharp.Net;

[DefaultMember("Item")]
public class CookieCollection : ICollection, IEnumerable
{
	private List<Cookie> _list; //Field offset: 0x10
	private object _sync; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 60
	}

	public bool IsSynchronized
	{
		 get { } //Length: 5
	}

	internal IEnumerable<Cookie> Sorted
	{
		 get { } //Length: 221
	}

	public object SyncRoot
	{
		 get { } //Length: 114
	}

	public CookieCollection() { }

	public void Add(Cookie cookie) { }

	private static int compareCookieWithinSorted(Cookie x, Cookie y) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	internal IEnumerable<Cookie> get_Sorted() { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	internal static CookieCollection Parse(string value, bool response) { }

	private static CookieCollection parseRequest(string value) { }

	private static CookieCollection parseResponse(string value) { }

	private int searchCookie(Cookie cookie) { }

	internal void SetOrRemove(Cookie cookie) { }

	internal void SetOrRemove(CookieCollection cookies) { }

	private static string[] splitCookieHeaderValue(string value) { }

}
