namespace UnityEngine.Purchasing.PaymentProviderService.PaymentProvider;

[Preserve]
internal class LookupStoreOverridesRequest : PaymentProviderApiBaseRequest
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, string> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__10_0(string v) { }

	}

	[CompilerGenerated]
	private readonly string <ProjectId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Store>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<string> <StoreOverrideId>k__BackingField; //Field offset: 0x20
	private string PathAndQueryParams; //Field offset: 0x28

	[Preserve]
	public string ProjectId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public string Store
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public List<string> StoreOverrideId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public LookupStoreOverridesRequest(string projectId, string store, List<string> storeOverrideId = null) { }

	public byte[] ConstructBody() { }

	public Dictionary<string, string> ConstructHeaders(IAccessToken accessToken, Configuration operationConfiguration = null) { }

	public string ConstructUrl(string requestBasePath) { }

	[CompilerGenerated]
	public string get_ProjectId() { }

	[CompilerGenerated]
	public string get_Store() { }

	[CompilerGenerated]
	public List<string> get_StoreOverrideId() { }

}
