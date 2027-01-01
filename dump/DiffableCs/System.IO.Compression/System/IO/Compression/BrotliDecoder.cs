namespace System.IO.Compression;

public struct BrotliDecoder : IDisposable
{
	private SafeBrotliDecoderHandle _state; //Field offset: 0x0
	private bool _disposed; //Field offset: 0x8

	public OperationStatus Decompress(ReadOnlySpan<byte> source, Span<byte> destination, out int bytesConsumed, out int bytesWritten) { }

	public void Dispose() { }

	internal void EnsureInitialized() { }

	private void EnsureNotDisposed() { }

	internal void InitializeDecoder() { }

	public static bool TryDecompress(ReadOnlySpan<byte> source, Span<byte> destination, out int bytesWritten) { }

}
