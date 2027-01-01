namespace System.Net.Http;

[Nullable(0)]
[NullableContext(1)]
internal abstract class SerializableHttpContent : HttpContent
{

	protected SerializableHttpContent() { }

	internal Stream ReadAsStream(CancellationToken cancellationToken) { }

	protected virtual void SerializeToStream(Stream stream, TransportContext context, CancellationToken cancellationToken) { }

}
