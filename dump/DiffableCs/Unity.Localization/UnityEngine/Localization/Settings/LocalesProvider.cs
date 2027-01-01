namespace UnityEngine.Localization.Settings;

public class LocalesProvider : ILocalesProvider, IPreloadRequired, IReset, IDisposable
{
	private readonly List<Locale> m_Locales; //Field offset: 0x10
	private AsyncOperationHandle m_LoadOperation; //Field offset: 0x18

	public List<Locale> Locales
	{
		 get { } //Length: 132
	}

	public AsyncOperationHandle PreloadOperation
	{
		 get { } //Length: 344
	}

	public LocalesProvider() { }

	public void AddLocale(Locale locale) { }

	protected override void Finalize() { }

	public Locale FindFallbackLocale(LocaleIdentifier localeIdentifier) { }

	public List<Locale> get_Locales() { }

	public AsyncOperationHandle get_PreloadOperation() { }

	public Locale GetLocale(LocaleIdentifier id) { }

	public Locale GetLocale(string code) { }

	public Locale GetLocale(SystemLanguage systemLanguage) { }

	public bool RemoveLocale(Locale locale) { }

	public void ResetState() { }

	private void System.IDisposable.Dispose() { }

}
