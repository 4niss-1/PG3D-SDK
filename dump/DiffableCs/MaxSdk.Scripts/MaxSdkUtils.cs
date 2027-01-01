//Type is in global namespace

public static class MaxSdkUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public int piece; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal int <CompareVersions>b__0(string version) { }

		internal int <CompareVersions>b__1(string version) { }

	}

	public enum VersionComparisonResult
	{
		Lesser = -1,
		Equal = 0,
		Greater = 1,
	}


	public static VersionComparisonResult CompareVersions(string versionA, string versionB) { }

	public static float GetAdaptiveBannerHeight(float width = -1) { }

	public static Nullable<bool> GetAdditionalConsentStatus(int atpId) { }

	public static bool GetBoolFromDictionary(IDictionary<string, object> dictionary, string key, bool defaultValue = false) { }

	private static Nullable<bool> GetConsentStatusValue(int consentStatus) { }

	public static Dictionary<string, object> GetDictionaryFromDictionary(IDictionary<string, object> dictionary, string key, Dictionary<string, object> defaultValue = null) { }

	public static double GetDoubleFromDictionary(IDictionary<string, object> dictionary, string key, int defaultValue = 0) { }

	public static float GetFloatFromDictionary(IDictionary<string, object> dictionary, string key, float defaultValue = 0) { }

	public static int GetIntFromDictionary(IDictionary<string, object> dictionary, string key, int defaultValue = 0) { }

	public static List<object> GetListFromDictionary(IDictionary<string, object> dictionary, string key, List<object> defaultValue = null) { }

	public static long GetLongFromDictionary(IDictionary<string, object> dictionary, string key, long defaultValue = 0) { }

	private static int GetPlatformSpecificAdditionalConsentStatus(int atpId) { }

	private static int GetPlatformSpecificPurposeConsentStatus(int purposeId) { }

	private static int GetPlatformSpecificSpecialFeatureOptInStatus(int specialFeatureId) { }

	private static int GetPlatformSpecificTcfConsentStatus(int vendorId) { }

	public static Nullable<bool> GetPurposeConsentStatus(int purposeId) { }

	public static float GetScreenDensity() { }

	public static Nullable<bool> GetSpecialFeatureOptInStatus(int specialFeatureId) { }

	public static string GetStringFromDictionary(IDictionary<string, object> dictionary, string key, string defaultValue = "") { }

	public static Nullable<bool> GetTcfConsentStatus(int vendorId) { }

	public static string InvariantCultureToString(object obj) { }

	public static bool IsNullOrEmpty(T[] array) { }

	public static bool IsPhysicalDevice() { }

	public static bool IsTablet() { }

	public static bool IsValidString(string toCheck) { }

	public static bool IsVersionInRange(string currentVersion, string minVersion, string maxVersion) { }

	public static string ParseColor(Color color) { }

	public static List<T> PropsStringsToList(string str) { }

}
