namespace MoonSharp.Interpreter.Interop;

internal class DelegateProxyFactory`2 : IProxyFactory<TProxy, TTarget>, IProxyFactory
{
	private Func<TTarget, TProxy> wrapDelegate; //Field offset: 0x0

	public Type ProxyType
	{
		 get { } //Length: 57
	}

	public Type TargetType
	{
		 get { } //Length: 57
	}

	public DelegateProxyFactory`2(Func<TTarget, TProxy> wrapDelegate) { }

	public TProxy CreateProxyObject(TTarget target) { }

	public object CreateProxyObject(object o) { }

	public Type get_ProxyType() { }

	public Type get_TargetType() { }

}
