namespace MoonSharp.Interpreter;

internal delegate ScriptFunctionDelegate`1
{

	public ScriptFunctionDelegate`1(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object[] args, AsyncCallback callback, object object) { }

	public virtual T EndInvoke(IAsyncResult result) { }

	public virtual T Invoke(object[] args) { }

}
