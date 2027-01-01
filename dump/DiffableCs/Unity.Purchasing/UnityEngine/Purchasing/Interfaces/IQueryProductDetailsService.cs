namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(1)]
internal interface IQueryProductDetailsService
{

	public Task<List<ProductDescription>> QueryProductDescriptions(IReadOnlyCollection<ProductDefinition> products) { }

	public Task<List<AndroidJavaObject>> QueryProductDetails(ProductDefinition product) { }

}
