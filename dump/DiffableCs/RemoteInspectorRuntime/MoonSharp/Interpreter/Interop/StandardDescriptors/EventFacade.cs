namespace MoonSharp.Interpreter.Interop.StandardDescriptors;

internal class EventFacade : IUserDataType
{
	private Func<object, ScriptExecutionContext, CallbackArguments, DynValue> m_AddCallback; //Field offset: 0x10
	private Func<object, ScriptExecutionContext, CallbackArguments, DynValue> m_RemoveCallback; //Field offset: 0x18
	private object m_Object; //Field offset: 0x20

	public EventFacade(EventMemberDescriptor parent, object obj) { }

	public EventFacade(Func<object, ScriptExecutionContext, CallbackArguments, DynValue> addCallback, Func<object, ScriptExecutionContext, CallbackArguments, DynValue> removeCallback, object obj) { }

	[CompilerGenerated]
	private DynValue <Index>b__5_0(ScriptExecutionContext c, CallbackArguments a) { }

	[CompilerGenerated]
	private DynValue <Index>b__5_1(ScriptExecutionContext c, CallbackArguments a) { }

	public DynValue Index(Script script, DynValue index, bool isDirectIndexing) { }

	public DynValue MetaIndex(Script script, string metaname) { }

	public bool SetIndex(Script script, DynValue index, DynValue value, bool isDirectIndexing) { }

}
