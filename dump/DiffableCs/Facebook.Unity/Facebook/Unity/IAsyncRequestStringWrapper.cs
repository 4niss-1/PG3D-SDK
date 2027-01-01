namespace Facebook.Unity;

internal interface IAsyncRequestStringWrapper
{

	public void Request(Uri url, HttpMethod method, WWWForm query = null, FacebookDelegate<IGraphResult> callback = null) { }

	public void Request(Uri url, HttpMethod method, IDictionary<string, string> formData = null, FacebookDelegate<IGraphResult> callback = null) { }

}
