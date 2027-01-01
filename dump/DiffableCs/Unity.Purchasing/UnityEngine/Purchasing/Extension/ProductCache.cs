namespace UnityEngine.Purchasing.Extension;

[Nullable(0)]
[NullableContext(1)]
internal class ProductCache : IProductCache, IReadOnlyProductCache
{
	[CompilerGenerated]
	private struct <FindOrResolveAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Product> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string storeSpecificId; //Field offset: 0x20
		[Nullable(0)]
		public ProductCache <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<ResolvedUSku> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private IStoreOverrideReverseLookupService m_ReverseLookup; //Field offset: 0x10
	private ObservableCollection<Product> m_Products; //Field offset: 0x18
	private readonly ReadOnlyObservableCollection<Product> m_ProductsReadOnly; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<string, Product> <productsByUSku>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Dictionary<string, Product> <productsByCatalogListingId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Dictionary<string, Product> <productsByStoreSpecificId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Dictionary<string, CatalogListing> <catalogListingsByStoreSpecificId>k__BackingField; //Field offset: 0x40

	private Dictionary<string, CatalogListing> catalogListingsByStoreSpecificId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<string, Product> productsByCatalogListingId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private Dictionary<string, Product> productsByStoreSpecificId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<string, Product> productsByUSku
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal ProductCache() { }

	public void Add(Product product) { }

	[NullableContext(2)]
	public Product AddCatalogListing(string uSku, CatalogListing listing) { }

	[NullableContext(2)]
	public Product Find(string uSku) { }

	[NullableContext(2)]
	public Product FindByCatalogListingId(string catalogListingId) { }

	[NullableContext(2)]
	public Product FindByStoreSpecificId(string storeSpecificId) { }

	[NullableContext(2)]
	public CatalogListing FindCatalogListingByStoreSpecificId(string storeSpecificId) { }

	public Product FindOrDefault(string uSku) { }

	[AsyncStateMachine(typeof(<FindOrResolveAsync>d__29))]
	public Task<Product> FindOrResolveAsync(string storeSpecificId) { }

	[CompilerGenerated]
	private Dictionary<string, CatalogListing> get_catalogListingsByStoreSpecificId() { }

	[CompilerGenerated]
	public Dictionary<string, Product> get_productsByCatalogListingId() { }

	[CompilerGenerated]
	private Dictionary<string, Product> get_productsByStoreSpecificId() { }

	[CompilerGenerated]
	public Dictionary<string, Product> get_productsByUSku() { }

	public ReadOnlyObservableCollection<Product> GetProducts() { }

	[NullableContext(2)]
	public Task<ResolvedUSku> ResolveByStoreSpecificIdAsync(string storeSpecificId) { }

	public void SetReverseLookupService(IStoreOverrideReverseLookupService service) { }

}
