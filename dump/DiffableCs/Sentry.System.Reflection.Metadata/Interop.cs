//Type is in global namespace

internal static class Interop
{
	internal static class Kernel32
	{

		internal static int ReadFile(SafeHandle handle, byte* bytes, int numBytesToRead, out int numBytesRead, nint mustBeZero) { }

	}


}
