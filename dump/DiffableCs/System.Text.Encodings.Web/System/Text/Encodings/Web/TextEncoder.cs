namespace System.Text.Encodings.Web;

public abstract class TextEncoder
{
	private static readonly byte[] s_noEscape; //Field offset: 0x0
	private byte[][] _asciiEscape; //Field offset: 0x10

	private static TextEncoder() { }

	public virtual OperationStatus EncodeUtf8(ReadOnlySpan<byte> utf8Source, Span<byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock = true) { }

	internal static OperationStatus EncodeUtf8Shim(TextEncoder encoder, ReadOnlySpan<byte> utf8Source, Span<byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<byte> utf8Text) { }

	internal static int FindFirstCharacterToEncodeUtf8Shim(TextEncoder encoder, ReadOnlySpan<byte> utf8Text) { }

	private byte[] GetAsciiEncoding(byte value) { }

	[CLSCompliant(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool TryEncodeUnicodeScalar(int unicodeScalar, char* buffer, int bufferLength, out int numberOfCharactersWritten) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool WillEncode(int unicodeScalar) { }

}
