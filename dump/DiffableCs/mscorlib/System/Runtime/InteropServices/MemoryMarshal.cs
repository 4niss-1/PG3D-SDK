namespace System.Runtime.InteropServices;

public static class MemoryMarshal
{

	public static Span<byte> AsBytes(Span<T> span) { }

	public static ReadOnlySpan<byte> AsBytes(ReadOnlySpan<T> span) { }

	public static Memory<T> AsMemory(ReadOnlyMemory<T> memory) { }

	public static Span<TTo> Cast(Span<TFrom> span) { }

	public static ReadOnlySpan<T> CreateReadOnlySpan(ref T reference, int length) { }

	internal static T GetNonNullPinnableReference(Span<T> span) { }

	internal static T GetNonNullPinnableReference(ReadOnlySpan<T> span) { }

	public static T GetReference(Span<T> span) { }

	public static T GetReference(ReadOnlySpan<T> span) { }

	public static T Read(ReadOnlySpan<byte> source) { }

	public static bool TryGetArray(ReadOnlyMemory<T> memory, out ArraySegment<T> segment) { }

	public static bool TryWrite(Span<byte> destination, ref T value) { }

	public static void Write(Span<byte> destination, ref T value) { }

}
