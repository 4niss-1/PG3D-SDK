namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal class Configuration
{
	public string BasePath; //Field offset: 0x10
	public Nullable<int> RequestTimeout; //Field offset: 0x18
	public Nullable<int> NumberOfRetries; //Field offset: 0x20
	public IDictionary<string, string> Headers; //Field offset: 0x28

	public Configuration(string basePath, Nullable<int> requestTimeout, Nullable<int> numRetries, IDictionary<string, string> headers) { }

	public static Configuration MergeConfigurations(Configuration a, Configuration b) { }

}
