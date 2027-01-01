namespace System.Net.Http.Headers;

internal delegate TryParseDelegate`1
{

	public TryParseDelegate`1(object object, nint method) { }

	public virtual bool Invoke(string value, out T result) { }

}
