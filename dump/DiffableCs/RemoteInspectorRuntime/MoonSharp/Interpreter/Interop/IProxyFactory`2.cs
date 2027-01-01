namespace MoonSharp.Interpreter.Interop;

internal interface IProxyFactory`2 : IProxyFactory
{

	public TProxy CreateProxyObject(TTarget target) { }

}
