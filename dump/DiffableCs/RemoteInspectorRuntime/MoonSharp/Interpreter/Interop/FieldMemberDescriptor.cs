namespace MoonSharp.Interpreter.Interop;

internal class FieldMemberDescriptor : IMemberDescriptor, IOptimizableDescriptor, IWireableDescriptor
{
	[CompilerGenerated]
	private FieldInfo <FieldInfo>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private InteropAccessMode <AccessMode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsStatic>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsConst>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsReadonly>k__BackingField; //Field offset: 0x29
	private object m_ConstValue; //Field offset: 0x30
	private Func<object, object> m_OptimizedGetter; //Field offset: 0x38

	public InteropAccessMode AccessMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public FieldInfo FieldInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsConst
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsReadonly
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsStatic
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MemberDescriptorAccess MemberAccess
	{
		 get { } //Length: 24
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public FieldMemberDescriptor(FieldInfo fi, InteropAccessMode accessMode) { }

	[CompilerGenerated]
	public InteropAccessMode get_AccessMode() { }

	[CompilerGenerated]
	public FieldInfo get_FieldInfo() { }

	[CompilerGenerated]
	public bool get_IsConst() { }

	[CompilerGenerated]
	public bool get_IsReadonly() { }

	[CompilerGenerated]
	public bool get_IsStatic() { }

	public MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public string get_Name() { }

	public DynValue GetValue(Script script, object obj) { }

	private void MoonSharp.Interpreter.Interop.BasicDescriptors.IOptimizableDescriptor.Optimize() { }

	internal void OptimizeGetter() { }

	public void PrepareForWiring(Table t) { }

	[CompilerGenerated]
	private void set_AccessMode(InteropAccessMode value) { }

	[CompilerGenerated]
	private void set_FieldInfo(FieldInfo value) { }

	[CompilerGenerated]
	private void set_IsConst(bool value) { }

	[CompilerGenerated]
	private void set_IsReadonly(bool value) { }

	[CompilerGenerated]
	private void set_IsStatic(bool value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	public void SetValue(Script script, object obj, DynValue v) { }

	public static FieldMemberDescriptor TryCreateIfVisible(FieldInfo fi, InteropAccessMode accessMode) { }

}
