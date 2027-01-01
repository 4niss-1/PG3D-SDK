namespace Newtonsoft.Json.Serialization;

internal delegate ExtensionDataSetter
{

	public ExtensionDataSetter(object object, nint method) { }

	[NullableContext(1)]
	public virtual void Invoke(object o, string key, object value) { }

}
