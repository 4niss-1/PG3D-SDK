namespace UnityEngine.Purchasing;

[NullableContext(1)]
internal interface IFetchProductsUseCase
{

	public void FetchProducts(List<ProductDefinition> productDefinitions, Action<List<Product>> fetchSuccessAction, Action<List<ProductDefinition>, string> fetchFailureAction, IRetryPolicy retryPolicy) { }

}
