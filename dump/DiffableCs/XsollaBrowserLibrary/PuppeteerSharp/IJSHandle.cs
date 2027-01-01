namespace PuppeteerSharp;

internal interface IJSHandle : IAsyncDisposable
{

	public bool Disposed
	{
		 get { } //Length: 0
	}

	public IExecutionContext ExecutionContext
	{
		 get { } //Length: 0
	}

	public RemoteObject RemoteObject
	{
		 get { } //Length: 0
	}

	public Task<IJSHandle> EvaluateFunctionHandleAsync(string pageFunction, object[] args) { }

	public bool get_Disposed() { }

	public IExecutionContext get_ExecutionContext() { }

	public RemoteObject get_RemoteObject() { }

	public Task<Dictionary<string, IJSHandle>> GetPropertiesAsync() { }

}
