namespace MoonSharp.Interpreter.Interop;

internal class StandardEnumUserDataDescriptor : DispatchingUserDataDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<object, long> <>9__23_0; //Field offset: 0x8
		public static Func<long, object> <>9__23_1; //Field offset: 0x10
		public static Func<object, long> <>9__23_2; //Field offset: 0x18
		public static Func<long, object> <>9__23_3; //Field offset: 0x20
		public static Func<object, long> <>9__23_4; //Field offset: 0x28
		public static Func<long, object> <>9__23_5; //Field offset: 0x30
		public static Func<object, long> <>9__23_6; //Field offset: 0x38
		public static Func<long, object> <>9__23_7; //Field offset: 0x40
		public static Func<object, ulong> <>9__24_0; //Field offset: 0x48
		public static Func<ulong, object> <>9__24_1; //Field offset: 0x50
		public static Func<object, ulong> <>9__24_2; //Field offset: 0x58
		public static Func<ulong, object> <>9__24_3; //Field offset: 0x60
		public static Func<object, ulong> <>9__24_4; //Field offset: 0x68
		public static Func<ulong, object> <>9__24_5; //Field offset: 0x70
		public static Func<object, ulong> <>9__24_6; //Field offset: 0x78
		public static Func<ulong, object> <>9__24_7; //Field offset: 0x80
		public static Func<ulong, ulong, ulong> <>9__31_0; //Field offset: 0x88
		public static Func<long, long, long> <>9__31_1; //Field offset: 0x90
		public static Func<ulong, ulong, ulong> <>9__32_0; //Field offset: 0x98
		public static Func<long, long, long> <>9__32_1; //Field offset: 0xA0
		public static Func<ulong, ulong, ulong> <>9__33_0; //Field offset: 0xA8
		public static Func<long, long, long> <>9__33_1; //Field offset: 0xB0
		public static Func<ulong, ulong> <>9__34_0; //Field offset: 0xB8
		public static Func<long, long> <>9__34_1; //Field offset: 0xC0
		public static Func<ulong, ulong, DynValue> <>9__35_0; //Field offset: 0xC8
		public static Func<long, long, DynValue> <>9__35_1; //Field offset: 0xD0
		public static Func<ulong, ulong, DynValue> <>9__36_0; //Field offset: 0xD8
		public static Func<long, long, DynValue> <>9__36_1; //Field offset: 0xE0

		private static <>c() { }

		public <>c() { }

		internal ulong <Callback_And>b__32_0(ulong v1, ulong v2) { }

		internal long <Callback_And>b__32_1(long v1, long v2) { }

		internal ulong <Callback_BwNot>b__34_0(ulong v1) { }

		internal long <Callback_BwNot>b__34_1(long v1) { }

		internal DynValue <Callback_HasAll>b__35_0(ulong v1, ulong v2) { }

		internal DynValue <Callback_HasAll>b__35_1(long v1, long v2) { }

		internal DynValue <Callback_HasAny>b__36_0(ulong v1, ulong v2) { }

		internal DynValue <Callback_HasAny>b__36_1(long v1, long v2) { }

		internal ulong <Callback_Or>b__31_0(ulong v1, ulong v2) { }

		internal long <Callback_Or>b__31_1(long v1, long v2) { }

		internal ulong <Callback_Xor>b__33_0(ulong v1, ulong v2) { }

		internal long <Callback_Xor>b__33_1(long v1, long v2) { }

		internal long <CreateSignedConversionFunctions>b__23_0(object o) { }

		internal object <CreateSignedConversionFunctions>b__23_1(long o) { }

		internal long <CreateSignedConversionFunctions>b__23_2(object o) { }

		internal object <CreateSignedConversionFunctions>b__23_3(long o) { }

		internal long <CreateSignedConversionFunctions>b__23_4(object o) { }

		internal object <CreateSignedConversionFunctions>b__23_5(long o) { }

		internal long <CreateSignedConversionFunctions>b__23_6(object o) { }

		internal object <CreateSignedConversionFunctions>b__23_7(long o) { }

		internal ulong <CreateUnsignedConversionFunctions>b__24_0(object o) { }

		internal object <CreateUnsignedConversionFunctions>b__24_1(ulong o) { }

		internal ulong <CreateUnsignedConversionFunctions>b__24_2(object o) { }

		internal object <CreateUnsignedConversionFunctions>b__24_3(ulong o) { }

		internal ulong <CreateUnsignedConversionFunctions>b__24_4(object o) { }

		internal object <CreateUnsignedConversionFunctions>b__24_5(ulong o) { }

		internal ulong <CreateUnsignedConversionFunctions>b__24_6(object o) { }

		internal object <CreateUnsignedConversionFunctions>b__24_7(ulong o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public Func<long, long, long> operation; //Field offset: 0x10
		public StandardEnumUserDataDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal DynValue <PerformBinaryOperationS>b__0(long v1, long v2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public Func<ulong, ulong, ulong> operation; //Field offset: 0x10
		public StandardEnumUserDataDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass28_0() { }

		internal DynValue <PerformBinaryOperationU>b__0(ulong v1, ulong v2) { }

	}

	[CompilerGenerated]
	private Type <UnderlyingType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsUnsigned>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsFlags>k__BackingField; //Field offset: 0x49
	private Func<object, ulong> m_EnumToULong; //Field offset: 0x50
	private Func<ulong, object> m_ULongToEnum; //Field offset: 0x58
	private Func<object, long> m_EnumToLong; //Field offset: 0x60
	private Func<long, object> m_LongToEnum; //Field offset: 0x68

	public bool IsFlags
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsUnsigned
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Type UnderlyingType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StandardEnumUserDataDescriptor(Type enumType, string friendlyName = null, string[] names = null, object[] values = null, Type underlyingType = null) { }

	private void AddEnumMethod(string name, DynValue dynValue) { }

	internal DynValue Callback_And(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_BwNot(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_HasAll(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_HasAny(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_Or(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_Xor(ScriptExecutionContext ctx, CallbackArguments args) { }

	private void CreateSignedConversionFunctions() { }

	private void CreateUnsignedConversionFunctions() { }

	private DynValue CreateValueSigned(long value) { }

	private DynValue CreateValueUnsigned(ulong value) { }

	private void FillMemberList(string[] names, object[] values) { }

	[CompilerGenerated]
	public bool get_IsFlags() { }

	[CompilerGenerated]
	public bool get_IsUnsigned() { }

	[CompilerGenerated]
	public Type get_UnderlyingType() { }

	private long GetValueSigned(DynValue dv) { }

	private ulong GetValueUnsigned(DynValue dv) { }

	public override bool IsTypeCompatible(Type type, object obj) { }

	public override DynValue MetaIndex(Script script, object obj, string metaname) { }

	private DynValue PerformBinaryOperationS(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<long, long, long> operation) { }

	private DynValue PerformBinaryOperationS(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<long, long, DynValue> operation) { }

	private DynValue PerformBinaryOperationU(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<ulong, ulong, DynValue> operation) { }

	private DynValue PerformBinaryOperationU(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<ulong, ulong, ulong> operation) { }

	private DynValue PerformUnaryOperationS(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<long, long> operation) { }

	private DynValue PerformUnaryOperationU(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<ulong, ulong> operation) { }

	[CompilerGenerated]
	private void set_IsFlags(bool value) { }

	[CompilerGenerated]
	private void set_IsUnsigned(bool value) { }

	[CompilerGenerated]
	private void set_UnderlyingType(Type value) { }

}
