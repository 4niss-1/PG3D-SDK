namespace Purchasing.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class AppleDataConverter
{

	public AppleDataConverter() { }

	internal Dictionary<string, IAppleSubscriptionInfo> ConvertAppleProductDetailsResponseToSubscriptionInfoMap(AppleProductDetailsResponse appleProductDetailsResponse) { }

	internal IAppleSubscriptionInfo ConvertAppleSubscriptionInfoResponseToSubscriptionInfo(AppleSubscriptionInfoResponse response) { }

}
