namespace MoonSharp.Interpreter;

internal class AutoDescribingUserDataDescriptor : IUserDataDescriptor
{
	private string m_FriendlyName; //Field offset: 0x10
	private Type m_Type; //Field offset: 0x18

	public string Name
	{
		 get { } //Length: 5
	}

	public Type Type
	{
		 get { } //Length: 5
	}

	public AutoDescribingUserDataDescriptor(Type type, string friendlyName) { }

	public string AsString(object obj) { }

	public string get_Name() { }

	public Type get_Type() { }

	public DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing) { }

	public bool IsTypeCompatible(Type type, object obj) { }

	public DynValue MetaIndex(Script script, object obj, string metaname) { }

	public bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing) { }

}
