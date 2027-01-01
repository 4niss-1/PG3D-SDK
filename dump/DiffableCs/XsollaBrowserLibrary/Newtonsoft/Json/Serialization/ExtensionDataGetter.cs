namespace Newtonsoft.Json.Serialization;

internal delegate ExtensionDataGetter
{

	public ExtensionDataGetter(object object, nint method) { }

	[NullableContext(1)]
	public virtual IEnumerable<KeyValuePair<object, object>> Invoke(object o) { }

}
