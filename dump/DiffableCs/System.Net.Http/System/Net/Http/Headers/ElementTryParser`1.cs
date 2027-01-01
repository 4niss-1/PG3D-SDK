namespace System.Net.Http.Headers;

internal delegate ElementTryParser`1
{

	public ElementTryParser`1(object object, nint method) { }

	public virtual bool Invoke(Lexer lexer, out T parsedValue, out Token token) { }

}
