namespace Microsoft.Win32.SafeHandles;

public sealed class SafeMemoryMappedFileHandle : SafeHandleZeroOrMinusOneIsInvalid
{

	public SafeMemoryMappedFileHandle(nint preexistingHandle, bool ownsHandle) { }

	protected override bool ReleaseHandle() { }

}
