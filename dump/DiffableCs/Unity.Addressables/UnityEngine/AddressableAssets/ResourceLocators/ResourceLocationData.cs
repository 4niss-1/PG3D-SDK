namespace UnityEngine.AddressableAssets.ResourceLocators;

public class ResourceLocationData
{
	[FormerlySerializedAs("m_keys")]
	[SerializeField]
	private string[] m_Keys; //Field offset: 0x10
	[FormerlySerializedAs("m_internalId")]
	[SerializeField]
	private string m_InternalId; //Field offset: 0x18
	[FormerlySerializedAs("m_provider")]
	[SerializeField]
	private string m_Provider; //Field offset: 0x20
	[FormerlySerializedAs("m_dependencies")]
	[SerializeField]
	private string[] m_Dependencies; //Field offset: 0x28
	[SerializeField]
	private SerializedType m_ResourceType; //Field offset: 0x30
	[SerializeField]
	private byte[] SerializedData; //Field offset: 0x50
	private object _Data; //Field offset: 0x58

	public object Data
	{
		 get { } //Length: 81
		 set { } //Length: 173
	}

	public string[] Dependencies
	{
		 get { } //Length: 5
	}

	public string InternalId
	{
		 get { } //Length: 5
	}

	public string[] Keys
	{
		 get { } //Length: 5
	}

	public string Provider
	{
		 get { } //Length: 5
	}

	public Type ResourceType
	{
		 get { } //Length: 11
	}

	public ResourceLocationData(string[] keys, string id, Type provider, Type t, string[] dependencies = null) { }

	public object get_Data() { }

	public string[] get_Dependencies() { }

	public string get_InternalId() { }

	public string[] get_Keys() { }

	public string get_Provider() { }

	public Type get_ResourceType() { }

	public void set_Data(object value) { }

}
