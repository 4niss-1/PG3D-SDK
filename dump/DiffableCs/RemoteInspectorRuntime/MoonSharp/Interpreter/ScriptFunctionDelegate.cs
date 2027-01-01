namespace MoonSharp.Interpreter;

internal delegate ScriptFunctionDelegate
{

	public ScriptFunctionDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object[] args, AsyncCallback callback, object object) { }

	public virtual object EndInvoke(IAsyncResult result) { }

	public virtual object Invoke(object[] args) { }

}
