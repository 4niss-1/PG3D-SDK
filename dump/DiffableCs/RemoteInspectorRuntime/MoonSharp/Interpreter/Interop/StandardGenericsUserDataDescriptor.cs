namespace MoonSharp.Interpreter.Interop;

internal class StandardGenericsUserDataDescriptor : IUserDataDescriptor, IGeneratorUserDataDescriptor
{
	[CompilerGenerated]
	private InteropAccessMode <AccessMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Type <Type>k__BackingField; //Field offset: 0x20

	public InteropAccessMode AccessMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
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
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StandardGenericsUserDataDescriptor(Type type, InteropAccessMode accessMode) { }

	public string AsString(object obj) { }

	public IUserDataDescriptor Generate(Type type) { }

	[CompilerGenerated]
	public InteropAccessMode get_AccessMode() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Type get_Type() { }

	public DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing) { }

	public bool IsTypeCompatible(Type type, object obj) { }

	public DynValue MetaIndex(Script script, object obj, string metaname) { }

	[CompilerGenerated]
	private void set_AccessMode(InteropAccessMode value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Type(Type value) { }

	public bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing) { }

}
