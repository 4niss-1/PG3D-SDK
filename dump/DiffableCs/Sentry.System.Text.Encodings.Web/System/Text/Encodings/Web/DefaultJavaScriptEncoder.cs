namespace System.Text.Encodings.Web;

internal sealed class DefaultJavaScriptEncoder : JavaScriptEncoder
{
	private sealed class EscaperImplementation : ScalarEscaperBase
	{
		internal static readonly EscaperImplementation Singleton; //Field offset: 0x0
		internal static readonly EscaperImplementation SingletonMinimallyEscaped; //Field offset: 0x8
		private readonly AsciiByteMap _preescapedMap; //Field offset: 0x10

		private static EscaperImplementation() { }

		private EscaperImplementation(bool allowMinimalEscaping) { }

		[CompilerGenerated]
		internal static int <EncodeUtf16>g__TryEncodeScalarAsHex|5_0(object this, Rune value, Span<char> destination) { }

		[CompilerGenerated]
		internal static int <EncodeUtf8>g__TryEncodeScalarAsHex|4_0(object this, Rune value, Span<byte> destination) { }

		internal override int EncodeUtf16(Rune value, Span<char> destination) { }

		internal override int EncodeUtf8(Rune value, Span<byte> destination) { }

	}

	internal static readonly DefaultJavaScriptEncoder BasicLatinSingleton; //Field offset: 0x0
	internal static readonly DefaultJavaScriptEncoder UnsafeRelaxedEscapingSingleton; //Field offset: 0x8
	private readonly OptimizedInboxTextEncoder _innerEncoder; //Field offset: 0x10

	private static DefaultJavaScriptEncoder() { }

	internal DefaultJavaScriptEncoder(TextEncoderSettings settings) { }

	private DefaultJavaScriptEncoder(TextEncoderSettings settings, bool allowMinimalJsonEscaping) { }

	private protected override OperationStatus EncodeCore(ReadOnlySpan<char> source, Span<char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock) { }

	private protected override OperationStatus EncodeUtf8Core(ReadOnlySpan<byte> utf8Source, Span<byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	private protected override int FindFirstCharacterToEncode(ReadOnlySpan<char> text) { }

	public override int FindFirstCharacterToEncode(char* text, int textLength) { }

	public override int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<byte> utf8Text) { }

	public override bool TryEncodeUnicodeScalar(int unicodeScalar, char* buffer, int bufferLength, out int numberOfCharactersWritten) { }

	public override bool WillEncode(int unicodeScalar) { }

}
