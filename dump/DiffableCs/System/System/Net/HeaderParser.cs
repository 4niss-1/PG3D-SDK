namespace System.Net;

internal delegate HeaderParser
{

	public HeaderParser(object object, nint method) { }

	public virtual string[] Invoke(string value) { }

}
