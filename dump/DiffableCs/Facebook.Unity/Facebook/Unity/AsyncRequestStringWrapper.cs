namespace Facebook.Unity;

internal class AsyncRequestStringWrapper : IAsyncRequestStringWrapper
{

	public AsyncRequestStringWrapper() { }

	public void Request(Uri url, HttpMethod method, IDictionary<string, string> formData = null, FacebookDelegate<IGraphResult> callback = null) { }

	public void Request(Uri url, HttpMethod method, WWWForm query = null, FacebookDelegate<IGraphResult> callback = null) { }

}
