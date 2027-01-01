namespace MoonSharp.Interpreter.Interop.BasicDescriptors;

internal abstract class DispatchingUserDataDescriptor : IUserDataDescriptor, IOptimizableDescriptor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public object obj; //Field offset: 0x10
		public DispatchingUserDataDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass50_0() { }

		internal DynValue <MultiDispatchLessThanOrEqual>b__0(ScriptExecutionContext context, CallbackArguments args) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		public object obj; //Field offset: 0x10
		public DispatchingUserDataDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass51_0() { }

		internal DynValue <MultiDispatchLessThan>b__0(ScriptExecutionContext context, CallbackArguments args) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		public object obj; //Field offset: 0x10
		public DispatchingUserDataDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass53_0() { }

		internal DynValue <MultiDispatchEqual>b__0(ScriptExecutionContext context, CallbackArguments args) { }

	}

	protected const string SPECIALNAME_INDEXER_GET; //Field offset: 0x0
	protected const string SPECIALNAME_INDEXER_SET; //Field offset: 0x0
	protected const string SPECIALNAME_CAST_EXPLICIT; //Field offset: 0x0
	protected const string SPECIALNAME_CAST_IMPLICIT; //Field offset: 0x0
	private int m_ExtMethodsVersion; //Field offset: 0x10
	private Dictionary<string, IMemberDescriptor> m_MetaMembers; //Field offset: 0x18
	private Dictionary<string, IMemberDescriptor> m_Members; //Field offset: 0x20
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Type <Type>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <FriendlyName>k__BackingField; //Field offset: 0x38

	public string FriendlyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IEnumerable<string> MemberNames
	{
		 get { } //Length: 68
	}

	public IEnumerable<KeyValuePair<string, IMemberDescriptor>> Members
	{
		 get { } //Length: 5
	}

	public IEnumerable<string> MetaMemberNames
	{
		 get { } //Length: 68
	}

	public IEnumerable<KeyValuePair<string, IMemberDescriptor>> MetaMembers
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
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected DispatchingUserDataDescriptor(Type type, string friendlyName = null) { }

	public void AddDynValue(string name, DynValue value) { }

	public void AddMember(string name, IMemberDescriptor desc) { }

	private void AddMemberTo(Dictionary<string, IMemberDescriptor> members, string name, IMemberDescriptor desc) { }

	public void AddMetaMember(string name, IMemberDescriptor desc) { }

	public virtual string AsString(object obj) { }

	protected static string Camelify(string name) { }

	private bool CheckEquality(object obj, object p1, object p2) { }

	private DynValue DispatchMetaOnMethod(Script script, object obj, string methodName) { }

	protected virtual DynValue ExecuteIndexer(IMemberDescriptor mdesc, Script script, object obj, DynValue index, DynValue value) { }

	public IMemberDescriptor FindMember(string memberName) { }

	public IMemberDescriptor FindMetaMember(string memberName) { }

	[CompilerGenerated]
	public string get_FriendlyName() { }

	public IEnumerable<string> get_MemberNames() { }

	public IEnumerable<KeyValuePair<string, IMemberDescriptor>> get_Members() { }

	public IEnumerable<string> get_MetaMemberNames() { }

	public IEnumerable<KeyValuePair<string, IMemberDescriptor>> get_MetaMembers() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Type get_Type() { }

	public bool HasMember(string exactName) { }

	public bool HasMetaMember(string exactName) { }

	public virtual DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing) { }

	public virtual bool IsTypeCompatible(Type type, object obj) { }

	public virtual DynValue MetaIndex(Script script, object obj, string metaname) { }

	private void MoonSharp.Interpreter.Interop.BasicDescriptors.IOptimizableDescriptor.Optimize() { }

	private DynValue MultiDispatchEqual(Script script, object obj) { }

	private DynValue MultiDispatchLessThan(Script script, object obj) { }

	private DynValue MultiDispatchLessThanOrEqual(Script script, object obj) { }

	private int PerformComparison(object obj, object p1, object p2) { }

	public void RemoveMember(string memberName) { }

	public void RemoveMetaMember(string memberName) { }

	[CompilerGenerated]
	private void set_FriendlyName(string value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Type(Type value) { }

	public virtual bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing) { }

	private DynValue TryDispatchLength(Script script, object obj) { }

	private DynValue TryDispatchToBool(Script script, object obj) { }

	private DynValue TryDispatchToNumber(Script script, object obj) { }

	protected virtual DynValue TryIndex(Script script, object obj, string indexName) { }

	private DynValue TryIndexOnExtMethod(Script script, object obj, string indexName) { }

	protected virtual bool TrySetIndex(Script script, object obj, string indexName, DynValue value) { }

	protected static string UpperFirstLetter(string name) { }

}
