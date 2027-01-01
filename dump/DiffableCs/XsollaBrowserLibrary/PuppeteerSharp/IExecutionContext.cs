namespace PuppeteerSharp;

internal interface IExecutionContext
{

	public Task<IJSHandle> EvaluateFunctionHandleAsync(string pageFunction, object[] args) { }

}
