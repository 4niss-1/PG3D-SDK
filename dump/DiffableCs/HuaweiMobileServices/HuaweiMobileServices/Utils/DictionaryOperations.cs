namespace HuaweiMobileServices.Utils;

[Extension]
internal static class DictionaryOperations
{

	[Extension]
	internal static Dictionary<string, object> AsDictionary(AndroidJavaObject javaList) { }

	[Extension]
	internal static AndroidJavaObject AsJavaHashMap(IDictionary<string, object> dictionary) { }

	private static void mapPut(AndroidJavaObject k, KeyValuePair<string, object> kvp, nint putMethod, AndroidJavaObject javaMap, string obje) { }

	internal static Dictionary<string, object> XMLtoDictionary(string xmlPath) { }

}
