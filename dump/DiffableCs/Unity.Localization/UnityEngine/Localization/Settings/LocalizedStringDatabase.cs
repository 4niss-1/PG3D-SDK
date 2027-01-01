namespace UnityEngine.Localization.Settings;

public class LocalizedStringDatabase
{
	public delegate MissingTranslation
	{

		public MissingTranslation(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string key, long keyId, TableReference tableReference, StringTable table, Locale locale, string noTranslationFoundMessage, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string key, long keyId, TableReference tableReference, StringTable table, Locale locale, string noTranslationFoundMessage) { }

	}

	private const string k_DefaultNoTranslationMessage; //Field offset: 0x0
	[SerializeField]
	private MissingTranslationBehavior m_MissingTranslationState; //Field offset: 0x90
	[CompilerGenerated]
	private MissingTranslation TranslationNotFound; //Field offset: 0x98
	[SerializeField]
	[Tooltip("The string that will be used when a localized value is missing. This is a Smart String which has access to the following placeholders:\n\t{key}: The name of the key\n\t{keyId}: The numeric Id of the key\n\t{table}: The table object, this can be further queried, for example {table.TableCollectionName}\n\t{locale}: The locale asset, this can be further queried, for example {locale.name}")]
	private string m_NoTranslationFoundMessage; //Field offset: 0xA0
	[SerializeReference]
	private SmartFormatter m_SmartFormat; //Field offset: 0xA8
	private StringTable m_MissingTranslationTable; //Field offset: 0xB0

	public event MissingTranslation TranslationNotFound
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public MissingTranslationBehavior MissingTranslationState
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public string NoTranslationFoundMessage
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public SmartFormatter SmartFormatter
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public LocalizedStringDatabase() { }

	[CompilerGenerated]
	public void add_TranslationNotFound(MissingTranslation value) { }

	protected internal virtual string GenerateLocalizedString(StringTable table, StringTableEntry entry, TableReference tableReference, TableEntryReference tableEntryReference, Locale locale, IList<object> arguments) { }

	public MissingTranslationBehavior get_MissingTranslationState() { }

	public string get_NoTranslationFoundMessage() { }

	public SmartFormatter get_SmartFormatter() { }

	public virtual string GetLocalizedString(TableReference tableReference, TableEntryReference tableEntryReference, IList<object> arguments, Locale locale = null, FallbackBehavior fallbackBehavior = 0) { }

	public virtual string GetLocalizedString(TableReference tableReference, TableEntryReference tableEntryReference, Locale locale = null, FallbackBehavior fallbackBehavior = 0, object[] arguments) { }

	public string GetLocalizedString(TableEntryReference tableEntryReference, Locale locale = null, FallbackBehavior fallbackBehavior = 0, object[] arguments) { }

	public string GetLocalizedString(TableEntryReference tableEntryReference, IList<object> arguments, Locale locale = null, FallbackBehavior fallbackBehavior = 0) { }

	public virtual AsyncOperationHandle<string> GetLocalizedStringAsync(TableReference tableReference, TableEntryReference tableEntryReference, Locale locale = null, FallbackBehavior fallbackBehavior = 0, object[] arguments) { }

	public virtual AsyncOperationHandle<string> GetLocalizedStringAsync(TableReference tableReference, TableEntryReference tableEntryReference, IList<object> arguments, Locale locale = null, FallbackBehavior fallbackBehavior = 0, IVariableGroup localVariables = null) { }

	public AsyncOperationHandle<string> GetLocalizedStringAsync(TableEntryReference tableEntryReference, Locale locale = null, FallbackBehavior fallbackBehavior = 0, object[] arguments) { }

	public AsyncOperationHandle<string> GetLocalizedStringAsync(TableEntryReference tableEntryReference, IList<object> arguments, Locale locale = null, FallbackBehavior fallbackBehavior = 0) { }

	internal virtual AsyncOperationHandle<string> GetLocalizedStringAsyncInternal(TableReference tableReference, TableEntryReference tableEntryReference, IList<object> arguments, Locale locale = null, FallbackBehavior fallbackBehavior = 0, IVariableGroup localVariables = null, bool autoRelease = true) { }

	private StringTable GetUntranslatedTextTempTable(TableReference tableReference) { }

	internal string ProcessUntranslatedText(string key, long keyId, TableReference tableReference, StringTable table, Locale locale) { }

	[CompilerGenerated]
	public void remove_TranslationNotFound(MissingTranslation value) { }

	public void set_MissingTranslationState(MissingTranslationBehavior value) { }

	public void set_NoTranslationFoundMessage(string value) { }

	public void set_SmartFormatter(SmartFormatter value) { }

}
