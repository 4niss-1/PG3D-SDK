namespace System;

[Extension]
internal static class FixedBufferExtensions
{

	[Extension]
	internal static bool FixedBufferEqualsString(ReadOnlySpan<char> span, string value) { }

	[Extension]
	internal static int GetFixedBufferStringLength(ReadOnlySpan<char> span) { }

	[Extension]
	internal static string GetStringFromFixedBuffer(ReadOnlySpan<char> span) { }

}
