namespace AppsFlyerSDK;

public class AppsFlyerPurchaseRevenueBridge : MonoBehaviour
{
	private static IAppsFlyerPurchaseRevenueDataSource _dataSource; //Field offset: 0x0
	private static IAppsFlyerPurchaseRevenueDataSourceStoreKit2 _dataSourceSK2; //Field offset: 0x8

	public AppsFlyerPurchaseRevenueBridge() { }

	public static Dictionary<string, object> GetAdditionalParametersForAndroid(HashSet<object> products, HashSet<object> transactions) { }

	public static void RegisterDataSource(IAppsFlyerPurchaseRevenueDataSource dataSource) { }

	public static void RegisterDataSourceStoreKit2(IAppsFlyerPurchaseRevenueDataSourceStoreKit2 dataSource) { }

}
