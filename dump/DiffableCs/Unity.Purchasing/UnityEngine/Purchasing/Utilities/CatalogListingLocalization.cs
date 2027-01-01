namespace UnityEngine.Purchasing.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class CatalogListingLocalization
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public string normalizedPlayer; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2, 2})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Language", "Script", "Region"})]
		public ValueTuple<string, string, string> player; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		[NullableContext(0)]
		internal bool <SelectLanguage>b__0(string l) { }

		[NullableContext(0)]
		internal bool <SelectLanguage>b__1(string l) { }

		[NullableContext(0)]
		internal bool <SelectLanguage>b__2(string l) { }

		[NullableContext(0)]
		internal bool <SelectLanguage>b__3(string l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public string playerCurrency; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <SelectCurrency>b__0(string c) { }

	}

	private readonly ICurrencyFormatter m_CurrencyFormatter; //Field offset: 0x10

	public CatalogListingLocalization(ICurrencyFormatter currencyFormatter) { }

	[NullableContext(2)]
	public string CreatePriceString(decimal price, string currencyCode, string playerLocale) { }

	[NullableContext(2)]
	private static string ImpliedScript(string language, string region) { }

	private static bool IsRegion(string subtag) { }

	private static string LanguageKey(string language) { }

	private static bool Matches(ValueTuple<string, string, string> candidate, ValueTuple<string, string, string> player, bool requireRegion) { }

	private static string NormalizeLocale(string locale) { }

	[NullableContext(2)]
	public string SelectCurrency(IReadOnlyCollection<string> currencies, string playerCurrency) { }

	[NullableContext(2)]
	public string SelectLanguage(IReadOnlyCollection<string> locales, string playerLocale) { }

	private static ValueTuple<string, string, string> Subtags(string normalizedLocale) { }

}
