namespace Newtonsoft.Json.Serialization;

public delegate SerializationCallback
{

	public SerializationCallback(object object, nint method) { }

	[NullableContext(1)]
	public virtual void Invoke(object o, StreamingContext context) { }

}
