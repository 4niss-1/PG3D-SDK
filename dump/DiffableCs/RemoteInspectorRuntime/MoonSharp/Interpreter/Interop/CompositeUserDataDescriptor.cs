namespace MoonSharp.Interpreter.Interop;

internal class CompositeUserDataDescriptor : IUserDataDescriptor
{
	private List<IUserDataDescriptor> m_Descriptors; //Field offset: 0x10
	private Type m_Type; //Field offset: 0x18

	public IList<IUserDataDescriptor> Descriptors
	{
		 get { } //Length: 5
	}

	public string Name
	{
		 get { } //Length: 93
	}

	public Type Type
	{
		 get { } //Length: 5
	}

	public CompositeUserDataDescriptor(List<IUserDataDescriptor> descriptors, Type type) { }

	public string AsString(object obj) { }

	public IList<IUserDataDescriptor> get_Descriptors() { }

	public string get_Name() { }

	public Type get_Type() { }

	public DynValue Index(Script script, object obj, DynValue index, bool isNameIndex) { }

	public bool IsTypeCompatible(Type type, object obj) { }

	public DynValue MetaIndex(Script script, object obj, string metaname) { }

	public bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isNameIndex) { }

}
