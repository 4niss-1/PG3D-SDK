namespace UnityEngine.ResourceManagement.ResourceLocations;

public class ResourceLocationBase : IResourceLocation
{
	private string m_Name; //Field offset: 0x10
	private string m_Id; //Field offset: 0x18
	private string m_ProviderId; //Field offset: 0x20
	private object m_Data; //Field offset: 0x28
	private int m_DependencyHashCode; //Field offset: 0x30
	private int m_HashCode; //Field offset: 0x34
	private Type m_Type; //Field offset: 0x38
	private List<IResourceLocation> m_Dependencies; //Field offset: 0x40
	private string m_PrimaryKey; //Field offset: 0x48

	public object Data
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public IList<IResourceLocation> Dependencies
	{
		 get { } //Length: 5
	}

	public int DependencyHashCode
	{
		 get { } //Length: 4
	}

	public bool HasDependencies
	{
		 get { } //Length: 69
	}

	public string InternalId
	{
		 get { } //Length: 5
	}

	public string PrimaryKey
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string ProviderId
	{
		 get { } //Length: 5
	}

	public Type ResourceType
	{
		 get { } //Length: 5
	}

	public ResourceLocationBase(string name, string id, string providerId, Type t, IResourceLocation[] dependencies) { }

	public void ComputeDependencyHash() { }

	public object get_Data() { }

	public IList<IResourceLocation> get_Dependencies() { }

	public int get_DependencyHashCode() { }

	public bool get_HasDependencies() { }

	public string get_InternalId() { }

	public string get_PrimaryKey() { }

	public string get_ProviderId() { }

	public Type get_ResourceType() { }

	public int Hash(Type t) { }

	public void set_Data(object value) { }

	public void set_PrimaryKey(string value) { }

	public override string ToString() { }

}
