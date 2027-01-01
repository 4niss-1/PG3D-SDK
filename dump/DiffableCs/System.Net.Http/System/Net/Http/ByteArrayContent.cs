namespace System.Net.Http;

public class ByteArrayContent : HttpContent
{
	private readonly byte[] content; //Field offset: 0x30
	private readonly int offset; //Field offset: 0x38
	private readonly int count; //Field offset: 0x3C

	public ByteArrayContent(byte[] content) { }

	protected override Task<Stream> CreateContentReadStreamAsync() { }

	protected override Task SerializeToStreamAsync(Stream stream, TransportContext context) { }

	protected internal override bool TryComputeLength(out long length) { }

}
