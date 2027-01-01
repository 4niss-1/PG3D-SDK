namespace System.Net.Http;

public class MultipartFormDataContent : MultipartContent
{

	public MultipartFormDataContent() { }

	public override void Add(HttpContent content) { }

	public void Add(HttpContent content, string name) { }

	private void AddContentDisposition(HttpContent content, string name, string fileName) { }

}
