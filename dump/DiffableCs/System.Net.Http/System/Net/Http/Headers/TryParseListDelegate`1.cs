namespace System.Net.Http.Headers;

internal delegate TryParseListDelegate`1
{

	public TryParseListDelegate`1(object object, nint method) { }

	public virtual bool Invoke(string value, int minimalCount, out List<T> result) { }

}
