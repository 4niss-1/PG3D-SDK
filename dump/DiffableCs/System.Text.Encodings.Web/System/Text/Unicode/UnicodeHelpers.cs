namespace System.Text.Unicode;

internal static class UnicodeHelpers
{
	private static uint[] _definedCharacterBitmapBigEndian; //Field offset: 0x0

	private static ReadOnlySpan<byte> DefinedCharsBitmapSpan
	{
		 get { } //Length: 76
	}

	private static UnicodeHelpers() { }

	private static uint[] CreateDefinedCharacterBitmapMachineEndian() { }

	public static OperationStatus DecodeScalarValueFromUtf8(ReadOnlySpan<byte> source, out uint result, out int bytesConsumed) { }

	private static ReadOnlySpan<byte> get_DefinedCharsBitmapSpan() { }

}
