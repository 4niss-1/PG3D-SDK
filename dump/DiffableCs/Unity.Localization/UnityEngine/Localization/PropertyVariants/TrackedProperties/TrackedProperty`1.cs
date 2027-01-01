namespace UnityEngine.Localization.PropertyVariants.TrackedProperties;

public class TrackedProperty`1 : ITrackedPropertyValue<TPrimitive>, ITrackedProperty, IStringProperty, ISerializationCallbackReceiver, ITrackedPropertyRemoveVariant
{
	internal class LocaleIdentifierValuePair
	{
		public LocaleIdentifier localeIdentifier; //Field offset: 0x0
		public TPrimitive value; //Field offset: 0x0

		public LocaleIdentifierValuePair() { }

	}

	[SerializeField]
	private string m_PropertyPath; //Field offset: 0x0
	[SerializeField]
	private List<LocaleIdentifierValuePair<TPrimitive>> m_VariantData; //Field offset: 0x0
	internal Dictionary<LocaleIdentifier, LocaleIdentifierValuePair<TPrimitive>> m_VariantLookup; //Field offset: 0x0

	public string PropertyPath
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public TrackedProperty`1() { }

	protected virtual TPrimitive ConvertFromString(string value) { }

	protected virtual string ConvertToString(TPrimitive value) { }

	public string get_PropertyPath() { }

	public bool GetValue(LocaleIdentifier localeIdentifier, out TPrimitive foundValue) { }

	public bool GetValue(LocaleIdentifier localeIdentifier, LocaleIdentifier fallback, out TPrimitive foundValue) { }

	public string GetValueAsString(LocaleIdentifier localeIdentifier) { }

	public string GetValueAsString(LocaleIdentifier localeIdentifier, LocaleIdentifier fallback) { }

	public bool HasVariant(LocaleIdentifier localeIdentifier) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public void RemoveVariant(LocaleIdentifier localeIdentifier) { }

	public void set_PropertyPath(string value) { }

	public void SetValue(LocaleIdentifier localeIdentifier, TPrimitive value) { }

	public void SetValueFromString(LocaleIdentifier localeIdentifier, string stringValue) { }

	public override string ToString() { }

}
