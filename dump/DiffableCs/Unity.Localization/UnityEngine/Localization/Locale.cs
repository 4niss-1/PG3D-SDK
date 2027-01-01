namespace UnityEngine.Localization;

public class Locale : ScriptableObject, IEquatable<Locale>, IComparable<Locale>, ISerializationCallbackReceiver, IFormatProvider
{
	[CompilerGenerated]
	private sealed class <GetFallbacks>d__20 : IEnumerable<Locale>, IEnumerable, IEnumerator<Locale>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Locale <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Locale <>4__this; //Field offset: 0x28
		private HashSet<Locale> <processedLocales>5__2; //Field offset: 0x30
		private PooledObject<HashSet<Locale>> <>7__wrap2; //Field offset: 0x38
		private IList<IMetadata> <entries>5__4; //Field offset: 0x48
		private int <i>5__5; //Field offset: 0x50

		private Locale System.Collections.Generic.IEnumerator<UnityEngine.Localization.Locale>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetFallbacks>d__20(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<Locale> System.Collections.Generic.IEnumerable<UnityEngine.Localization.Locale>.GetEnumerator() { }

		[DebuggerHidden]
		private Locale System.Collections.Generic.IEnumerator<UnityEngine.Localization.Locale>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private LocaleIdentifier m_Identifier; //Field offset: 0x18
	[MetadataType(MetadataType::Locale (1))]
	[SerializeField]
	private MetadataCollection m_Metadata; //Field offset: 0x28
	[SerializeField]
	private string m_LocaleName; //Field offset: 0x30
	[SerializeField]
	private string m_CustomFormatCultureCode; //Field offset: 0x38
	[SerializeField]
	private bool m_UseCustomFormatter; //Field offset: 0x40
	[SerializeField]
	private ushort m_SortOrder; //Field offset: 0x42
	private IFormatProvider m_Formatter; //Field offset: 0x48

	public string CustomFormatterCode
	{
		 get { } //Length: 5
		 set { } //Length: 46
	}

	public virtual IFormatProvider Formatter
	{
		 get { } //Length: 260
		 set { } //Length: 13
	}

	public LocaleIdentifier Identifier
	{
		 get { } //Length: 11
		 set { } //Length: 18
	}

	public string LocaleName
	{
		 get { } //Length: 142
		 set { } //Length: 13
	}

	public MetadataCollection Metadata
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public ushort SortOrder
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public bool UseCustomFormatter
	{
		 get { } //Length: 5
		 set { } //Length: 22
	}

	public Locale() { }

	public int CompareTo(Locale other) { }

	public static Locale CreateLocale(CultureInfo cultureInfo) { }

	public static Locale CreateLocale(SystemLanguage language) { }

	public static Locale CreateLocale(LocaleIdentifier identifier) { }

	public static Locale CreateLocale(string code) { }

	public bool Equals(Locale other) { }

	public string get_CustomFormatterCode() { }

	public virtual IFormatProvider get_Formatter() { }

	public LocaleIdentifier get_Identifier() { }

	public string get_LocaleName() { }

	public MetadataCollection get_Metadata() { }

	public ushort get_SortOrder() { }

	public bool get_UseCustomFormatter() { }

	[Obsolete("GetFallback is obsolete, please use GetFallbacks.")]
	public virtual Locale GetFallback() { }

	[IteratorStateMachine(typeof(<GetFallbacks>d__20))]
	public IEnumerable<Locale> GetFallbacks() { }

	internal static CultureInfo GetFormatter(bool useCustom, LocaleIdentifier localeIdentifier, string customCode) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public void set_CustomFormatterCode(string value) { }

	public virtual void set_Formatter(IFormatProvider value) { }

	public void set_Identifier(LocaleIdentifier value) { }

	public void set_LocaleName(string value) { }

	public void set_Metadata(MetadataCollection value) { }

	public void set_SortOrder(ushort value) { }

	public void set_UseCustomFormatter(bool value) { }

	private object System.IFormatProvider.GetFormat(Type formatType) { }

	public override string ToString() { }

}
