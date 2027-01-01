namespace MoonSharp.Interpreter.Interop;

internal sealed class ProxyUserDataDescriptor : IUserDataDescriptor
{
	private IUserDataDescriptor m_ProxyDescriptor; //Field offset: 0x10
	private IProxyFactory m_ProxyFactory; //Field offset: 0x18
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20

	public IUserDataDescriptor InnerDescriptor
	{
		 get { } //Length: 5
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Type Type
	{
		 get { } //Length: 73
	}

	internal ProxyUserDataDescriptor(IProxyFactory proxyFactory, IUserDataDescriptor proxyDescriptor, string friendlyName = null) { }

	public string AsString(object obj) { }

	public IUserDataDescriptor get_InnerDescriptor() { }

	[CompilerGenerated]
	public string get_Name() { }

	public Type get_Type() { }

	public DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing) { }

	public bool IsTypeCompatible(Type type, object obj) { }

	public DynValue MetaIndex(Script script, object obj, string metaname) { }

	private object Proxy(object obj) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	public bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing) { }

}
