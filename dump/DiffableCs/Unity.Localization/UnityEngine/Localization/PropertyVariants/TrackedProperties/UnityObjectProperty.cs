namespace UnityEngine.Localization.PropertyVariants.TrackedProperties;

public class UnityObjectProperty : ITrackedPropertyValue<Object>, ITrackedProperty, ISerializationCallbackReceiver
{
	internal class LocaleIdentifierValuePair
	{
		public LocaleIdentifier localeIdentifier; //Field offset: 0x10
		public LazyLoadReference<Object> value; //Field offset: 0x20

		public LocaleIdentifierValuePair() { }

	}

	[SerializeField]
	private string m_PropertyPath; //Field offset: 0x10
	[SerializeField]
	private string m_TypeString; //Field offset: 0x18
	[SerializeField]
	private List<LocaleIdentifierValuePair> m_VariantData; //Field offset: 0x20
	internal Dictionary<LocaleIdentifier, LocaleIdentifierValuePair> m_VariantLookup; //Field offset: 0x28
	[CompilerGenerated]
	private Type <PropertyType>k__BackingField; //Field offset: 0x30

	public string PropertyPath
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public Type PropertyType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public UnityObjectProperty() { }

	public string get_PropertyPath() { }

	[CompilerGenerated]
	public Type get_PropertyType() { }

	public bool GetValue(LocaleIdentifier localeIdentifier, out Object foundValue) { }

	public bool GetValue(LocaleIdentifier localeIdentifier, LocaleIdentifier fallback, out Object foundValue) { }

	public bool HasVariant(LocaleIdentifier localeIdentifier) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public void RemoveVariant(LocaleIdentifier localeIdentifier) { }

	public void set_PropertyPath(string value) { }

	[CompilerGenerated]
	public void set_PropertyType(Type value) { }

	public void SetValue(LocaleIdentifier localeIdentifier, Object newValue) { }

}
