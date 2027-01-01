namespace System.Net;

internal class ChunkedInputStream : RequestStream
{
	private class ReadBufferState
	{
		public byte[] Buffer; //Field offset: 0x10
		public int Offset; //Field offset: 0x18
		public int Count; //Field offset: 0x1C
		public int InitialCount; //Field offset: 0x20
		public HttpStreamAsyncResult Ares; //Field offset: 0x28

		public ReadBufferState(byte[] buffer, int offset, int count, HttpStreamAsyncResult ares) { }

	}

	private bool disposed; //Field offset: 0x50
	private MonoChunkParser decoder; //Field offset: 0x58
	private HttpListenerContext context; //Field offset: 0x60
	private bool no_more_data; //Field offset: 0x68

	public ChunkedInputStream(HttpListenerContext context, Stream stream, byte[] buffer, int offset, int length) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cback, object state) { }

	public override void Close() { }

	public override int EndRead(IAsyncResult ares) { }

	private void OnRead(IAsyncResult base_ares) { }

	public override int Read(out byte[] buffer, int offset, int count) { }

}
