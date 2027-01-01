namespace Facebook.Unity;

[Extension]
internal static class Utilities
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<object, string> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ParsePermissionFromResult>b__19_0(object permission) { }

	}

	public delegate Callback`1
	{

		public Callback`1(object object, nint method) { }

		public virtual void Invoke(T obj) { }

	}


	[Extension]
	public static string AbsoluteUrlOrEmptyString(Uri uri) { }

	public static string FormatToString(string baseString, string className, IDictionary<string, string> propertiesAndValues) { }

	public static DateTime FromTimestamp(int timestamp) { }

	public static string GetUserAgent(string productName, string productVersion) { }

	[Extension]
	public static T GetValueOrDefault(IDictionary<string, object> dictionary, string key, bool logWarning = true) { }

	public static AccessToken ParseAccessTokenFromResult(IDictionary<string, object> resultDictionary) { }

	public static AuthenticationToken ParseAuthenticationTokenFromResult(IDictionary<string, object> resultDictionary) { }

	public static IList<Product> ParseCatalogFromResult(IDictionary<string, object> resultDictionary) { }

	private static DateTime ParseExpirationDateFromResult(IDictionary<string, object> resultDictionary) { }

	public static IDictionary<string, string> ParseInnerStringDictionary(IDictionary<string, object> resultDictionary, string key) { }

	private static Nullable<DateTime> ParseLastRefreshFromResult(IDictionary<string, object> resultDictionary) { }

	private static ICollection<string> ParsePermissionFromResult(IDictionary<string, object> resultDictionary) { }

	public static Product ParseProductFromCatalogResult(IDictionary<string, object> product, bool isWindows = false) { }

	public static Purchase ParsePurchaseFromDictionary(IDictionary<string, object> purchase, bool isWindows = false) { }

	public static Purchase ParsePurchaseFromResult(IDictionary<string, object> resultDictionary) { }

	public static IList<Purchase> ParsePurchasesFromResult(IDictionary<string, object> resultDictionary) { }

	public static IDictionary<string, string> ParseStringDictionaryFromString(string input) { }

	public static IList<SubscribableProduct> ParseSubscribableCatalogFromResult(IDictionary<string, object> resultDictionary) { }

	public static SubscribableProduct ParseSubscribableProductFromCatalogResult(IDictionary<string, object> product, bool isWindows = false) { }

	public static Subscription ParseSubscriptionFromDictionary(IDictionary<string, object> subscription, bool isWindows = false) { }

	public static Subscription ParseSubscriptionFromResult(IDictionary<string, object> resultDictionary) { }

	public static IList<Subscription> ParseSubscriptionsFromResult(IDictionary<string, object> resultDictionary) { }

	[Extension]
	public static string ToCommaSeparateList(IEnumerable<string> list) { }

	[Extension]
	public static string ToJson(IDictionary<string, object> dictionary) { }

	[Extension]
	public static string ToStringNullOk(object obj) { }

	[Extension]
	public static long TotalSeconds(DateTime dateTime) { }

	[Extension]
	public static bool TryGetValue(IDictionary<string, object> dictionary, string key, out T value) { }

}
