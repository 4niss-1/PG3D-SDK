namespace System.Runtime.Remoting.Activation;

internal class ContextLevelActivator : IActivator
{
	private IActivator m_NextActivator; //Field offset: 0x10

	public IActivator NextActivator
	{
		 get { } //Length: 5
	}

	public ContextLevelActivator(IActivator next) { }

	public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall) { }

	public IActivator get_NextActivator() { }

}
