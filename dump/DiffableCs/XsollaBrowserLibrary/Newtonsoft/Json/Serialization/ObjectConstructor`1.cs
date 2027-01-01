namespace Newtonsoft.Json.Serialization;

internal delegate ObjectConstructor`1
{

	public ObjectConstructor`1(object object, nint method) { }

	[NullableContext(1)]
	public virtual object Invoke(object[] args) { }

}
