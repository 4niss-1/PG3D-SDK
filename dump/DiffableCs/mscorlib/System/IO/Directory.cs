namespace System.IO;

public static class Directory
{

	public static DirectoryInfo CreateDirectory(string path) { }

	public static void Delete(string path, bool recursive) { }

	public static IEnumerable<string> EnumerateDirectories(string path, string searchPattern, SearchOption searchOption) { }

	public static IEnumerable<string> EnumerateDirectories(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	public static IEnumerable<string> EnumerateFiles(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	public static IEnumerable<string> EnumerateFiles(string path, string searchPattern) { }

	public static IEnumerable<string> EnumerateFiles(string path) { }

	public static bool Exists(string path) { }

	public static string GetCurrentDirectory() { }

	public static string[] GetDirectories(string path) { }

	public static string[] GetDirectories(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	public static string GetDirectoryRoot(string path) { }

	public static string[] GetFiles(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	public static string[] GetFiles(string path, string searchPattern, SearchOption searchOption) { }

	public static string[] GetFiles(string path, string searchPattern) { }

	public static string[] GetFiles(string path) { }

	public static string[] GetLogicalDrives() { }

	public static DirectoryInfo GetParent(string path) { }

	internal static string InsecureGetCurrentDirectory() { }

	internal static IEnumerable<string> InternalEnumeratePaths(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options) { }

	internal static string InternalGetDirectoryRoot(string path) { }

}
