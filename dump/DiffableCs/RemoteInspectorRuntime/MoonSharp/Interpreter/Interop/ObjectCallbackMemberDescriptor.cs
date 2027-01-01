namespace MoonSharp.Interpreter.Interop;

internal class ObjectCallbackMemberDescriptor : FunctionMemberDescriptorBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<object, ScriptExecutionContext, CallbackArguments, object> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object <.ctor>b__1_0(object o, ScriptExecutionContext c, CallbackArguments a) { }

	}

	private Func<object, ScriptExecutionContext, CallbackArguments, object> m_CallbackFunc; //Field offset: 0x48

	public ObjectCallbackMemberDescriptor(string funcName) { }

	public ObjectCallbackMemberDescriptor(string funcName, Func<object, ScriptExecutionContext, CallbackArguments, object> callBack) { }

	public ObjectCallbackMemberDescriptor(string funcName, Func<object, ScriptExecutionContext, CallbackArguments, object> callBack, ParameterDescriptor[] parameters) { }

	public override DynValue Execute(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

}
