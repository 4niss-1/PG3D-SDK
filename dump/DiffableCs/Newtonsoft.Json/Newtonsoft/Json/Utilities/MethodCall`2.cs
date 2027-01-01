namespace Newtonsoft.Json.Utilities;

internal delegate MethodCall`2
{

	public MethodCall`2(object object, nint method) { }

	[NullableContext(1)]
	public virtual TResult Invoke(T target, object[] args) { }

}
