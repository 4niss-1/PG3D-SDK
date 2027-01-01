namespace MoonSharp.Interpreter.Interop.StandardDescriptors.HardwiredDescriptors;

internal abstract class HardwiredMethodMemberDescriptor : FunctionMemberDescriptorBase
{

	protected HardwiredMethodMemberDescriptor() { }

	private int CalcArgsCount(object[] pars) { }

	public override DynValue Execute(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

	protected abstract object Invoke(Script script, object obj, object[] pars, int argscount) { }

}
