namespace Newtonsoft.Json.Serialization;

public delegate SerializationErrorCallback
{

	public SerializationErrorCallback(object object, nint method) { }

	[NullableContext(1)]
	public virtual void Invoke(object o, StreamingContext context, ErrorContext errorContext) { }

}
