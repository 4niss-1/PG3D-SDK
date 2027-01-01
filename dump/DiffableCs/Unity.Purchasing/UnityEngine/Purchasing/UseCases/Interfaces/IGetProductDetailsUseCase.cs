namespace UnityEngine.Purchasing.UseCases.Interfaces;

[NullableContext(1)]
internal interface IGetProductDetailsUseCase
{

	public Dictionary<string, string> GetProductDetails() { }

}
