namespace Microsoft.Win32.SafeHandles;

public sealed class SafeMemoryMappedViewHandle : SafeBuffer
{
	private nint mmap_handle; //Field offset: 0x28

	internal SafeMemoryMappedViewHandle(nint mmap_handle, nint base_address, long size) { }

	internal void Flush() { }

	protected override bool ReleaseHandle() { }

}
