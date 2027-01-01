namespace UnityEngine.Localization.Components;

[AddComponentMenu("Localization/Localize String Event")]
public class LocalizeStringEvent : LocalizedMonoBehaviour
{
	[SerializeField]
	private LocalizedString m_StringReference; //Field offset: 0x20
	[SerializeField]
	private List<Object> m_FormatArguments; //Field offset: 0x28
	[SerializeField]
	private UnityEventString m_UpdateString; //Field offset: 0x30
	private ChangeHandler m_ChangeHandler; //Field offset: 0x38

	public UnityEventString OnUpdateString
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public LocalizedString StringReference
	{
		 get { } //Length: 5
		 set { } //Length: 98
	}

	public LocalizeStringEvent() { }

	internal virtual void ClearChangeHandler() { }

	public UnityEventString get_OnUpdateString() { }

	public LocalizedString get_StringReference() { }

	private void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	public void RefreshString() { }

	internal virtual void RegisterChangeHandler() { }

	public void set_OnUpdateString(UnityEventString value) { }

	public void set_StringReference(LocalizedString value) { }

	public void SetEntry(string entryName) { }

	public void SetTable(string tableReference) { }

	protected virtual void UpdateString(string value) { }

}
