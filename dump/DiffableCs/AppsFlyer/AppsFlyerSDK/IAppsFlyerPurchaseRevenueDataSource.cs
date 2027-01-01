namespace AppsFlyerSDK;

public interface IAppsFlyerPurchaseRevenueDataSource
{

	public Dictionary<string, object> PurchaseRevenueAdditionalParametersForProducts(HashSet<object> products, HashSet<object> transactions) { }

}
