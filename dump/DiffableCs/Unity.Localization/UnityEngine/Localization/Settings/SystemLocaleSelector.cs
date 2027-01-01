namespace UnityEngine.Localization.Settings;

public class SystemLocaleSelector : IStartupLocaleSelector
{

	public SystemLocaleSelector() { }

	private static Locale FindLocaleOrFallback(LocaleIdentifier localeIdentifier, ILocalesProvider availableLocales) { }

	protected virtual SystemLanguage GetApplicationSystemLanguage() { }

	public Locale GetStartupLocale(ILocalesProvider availableLocales) { }

	protected virtual CultureInfo GetSystemCulture() { }

}
