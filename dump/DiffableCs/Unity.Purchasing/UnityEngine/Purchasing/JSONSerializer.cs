namespace UnityEngine.Purchasing;

internal class JSONSerializer
{

	private static string BuildPurchaseFailureDescriptionMessage(Dictionary<string, object> dic) { }

	private static Dictionary<string, Dictionary<string, object>> BuildSk2ProductDetailsLookup(Dictionary<string, object> root) { }

	private static Dictionary<string, Dictionary<string, object>> BuildSk2ProductsLookup(Dictionary<string, object> root) { }

	public static PurchaseFailureDescription DeserializeFailureReason(string json, IProductCache productCache) { }

	public static Dictionary<string, Dictionary<string, object>> DeserializeFetchedPurchases(string json) { }

	private static ProductMetadata DeserializeMetadata(Dictionary<string, object> data) { }

	public static List<ProductDescription> DeserializeProductDescriptions(string json) { }

	public static List<ProductDescription> DeserializeProductDescriptionsFromFetchProductsSk2(string json) { }

	public static Dictionary<string, string> DeserializeProductDetailsSK1(string json) { }

	public static Dictionary<string, string> DeserializeProductDetailsSK2(string json) { }

	public static Dictionary<string, object> DeserializePurchaseDetails(string purchaseDetailJson) { }

	private static Dictionary<string, object> EncodeProductDef(ProductDefinition product) { }

	public static string MergeProductsJson(string previousJson, string currentJson) { }

	private static void MergeSk1Products(List<object> previousList, List<object> currentList) { }

	private static void MergeSk2ProductDetails(Dictionary<string, object> previousRoot, Dictionary<string, object> currentRoot) { }

	private static void MergeSk2Products(Dictionary<string, object> previousRoot, Dictionary<string, object> currentRoot) { }

	public static string SerializeProductDef(ProductDefinition product) { }

	public static string SerializeProductDefs(IEnumerable<ProductDefinition> products) { }

	private static List<ProductDescription> TryDeserializeProductDescriptionsFromFetchProductsSk2(string json) { }

	private static Dictionary<string, string> TryDeserializeProductDetailsSK1(string json) { }

}
