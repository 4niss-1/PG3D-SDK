namespace System.IO.MemoryMappedFiles;

internal static class MemoryMapImpl
{

	private static void CheckString(string name, string value) { }

	internal static void CloseMapping(nint handle) { }

	internal static void ConfigureHandleInheritability(nint handle, HandleInheritability inheritability) { }

	private static Exception CreateException(int error, string path) { }

	internal static void Flush(nint file_handle) { }

	internal static void Map(nint handle, long offset, ref long size, MemoryMappedFileAccess access, out nint mmap_handle, out nint base_address) { }

	private static int MapInternal(nint handle, long offset, ref long size, MemoryMappedFileAccess access, out nint mmap_handle, out nint base_address) { }

	internal static nint OpenHandle(nint handle, string mapName, out long capacity, MemoryMappedFileAccess access, MemoryMappedFileOptions options) { }

	private static nint OpenHandleInternal(nint handle, char* mapName, int mapName_length, out long capacity, MemoryMappedFileAccess access, MemoryMappedFileOptions options, out int error) { }

	private static int StringLength(string a) { }

	internal static bool Unmap(nint mmap_handle) { }

}
