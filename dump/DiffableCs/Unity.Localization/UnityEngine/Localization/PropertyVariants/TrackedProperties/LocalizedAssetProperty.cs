namespace UnityEngine.Localization.PropertyVariants.TrackedProperties;

public class LocalizedAssetProperty : ITrackedProperty
{
	[SerializeReference]
	private LocalizedAssetBase m_Localized; //Field offset: 0x10
	[SerializeField]
	private string m_PropertyPath; //Field offset: 0x18

	public LocalizedAssetBase LocalizedObject
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string PropertyPath
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public LocalizedAssetProperty() { }

	public LocalizedAssetBase get_LocalizedObject() { }

	public string get_PropertyPath() { }

	public bool HasVariant(LocaleIdentifier localeIdentifier) { }

	public void set_LocalizedObject(LocalizedAssetBase value) { }

	public void set_PropertyPath(string value) { }

}
