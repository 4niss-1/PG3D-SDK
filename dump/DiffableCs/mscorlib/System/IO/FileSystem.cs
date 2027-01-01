namespace System.IO;

internal static class FileSystem
{
	private class UnitySafeFindHandle : SafeFindHandle
	{
		private readonly nint m_Handle; //Field offset: 0x20

		public nint Handle
		{
			 get { } //Length: 5
		}

		public override bool IsInvalid
		{
			 get { } //Length: 9
		}

		public UnitySafeFindHandle(nint handle) { }

		protected override void Dispose(bool disposing) { }

		public nint get_Handle() { }

		public override bool get_IsInvalid() { }

	}


	private static void BrokeredCopyFile(string sourcePath, string destPath, bool overwrite, ref int error) { }

	private static bool BrokeredCreateDirectory(string path) { }

	private static bool BrokeredDeleteFile(string path) { }

	private static nint BrokeredFindFirstFile(string searchPath, ref string resultFilePath, ref uint attributes) { }

	private static bool BrokeredFindNextFile(nint handle, ref string resultFilePath, ref uint attributes) { }

	private static bool BrokeredGetFileAttributes(string path, ref WIN32_FILE_ATTRIBUTE_DATA data) { }

	private static bool BrokeredMoveFile(string sourceFullPath, string destFullPath) { }

	private static nint BrokeredOpenFile(string lpFileName, int dwDesiredAccess, int dwShareMode, int dwCreationDisposition, int dwFlagsAndAttributes) { }

	private static bool BrokeredRemoveDirectory(string path) { }

	private static int BrokeredSafeFindHandleDispose(nint handle) { }

	public static void CopyFile(string sourceFullPath, string destFullPath, bool overwrite) { }

	public static void CreateDirectory(string fullPath) { }

	public static void DeleteFile(string fullPath) { }

	private static bool DirectoryExists(string path, out int lastError) { }

	public static bool DirectoryExists(string fullPath) { }

	public static bool FileExists(string fullPath) { }

	internal static int FillAttributeInfo(string path, ref WIN32_FILE_ATTRIBUTE_DATA data, bool returnErrorOnNotFound) { }

	public static FileAttributes GetAttributes(string fullPath) { }

	private static void GetFindData(string fullPath, ref WIN32_FIND_DATA findData) { }

	public static string[] GetLogicalDrives() { }

	private static bool IsNameSurrogateReparsePoint(ref WIN32_FIND_DATA data) { }

	public static void MoveFile(string sourceFullPath, string destFullPath) { }

	private static SafeFileHandle OpenHandle(string fullPath, bool asDirectory) { }

	public static void RemoveDirectory(string fullPath, bool recursive) { }

	private static void RemoveDirectoryInternal(string fullPath, bool topLevel, bool allowDirectoryNotEmpty = false) { }

	private static void RemoveDirectoryRecursive(string fullPath, ref WIN32_FIND_DATA findData, bool topLevel) { }

	private static string RemoveExtendedPathPrefix(string path) { }

	public static void SetLastWriteTime(string fullPath, DateTimeOffset time, bool asDirectory) { }

	private static int UnityCopyFile(string sourceFullPath, string destFullPath, bool failIfExists) { }

	private static bool UnityCreateDirectory(string name) { }

	internal static nint UnityCreateFile_IntPtr(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, FileMode dwCreationDisposition, int dwFlagsAndAttributes) { }

	private static bool UnityDeleteFile(string path) { }

	private static SafeFindHandle UnityFindFirstFile(string path, ref WIN32_FIND_DATA findData) { }

	private static bool UnityFindNextFile(SafeFindHandle handle, ref WIN32_FIND_DATA findData) { }

	private static bool UnityGetFileAttributesEx(string path, ref WIN32_FILE_ATTRIBUTE_DATA data) { }

	private static bool UnityMoveFile(string sourceFullPath, string destFullPath) { }

	private static bool UnityRemoveDirectory(string fullPath) { }

}
