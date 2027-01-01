namespace Purchasing.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class AppleJsonSubscriptionInfoDeserializer
{

	public AppleJsonSubscriptionInfoDeserializer() { }

	internal IAppleSubscriptionInfo AppleSubscriptionInfoResponseToSubscriptionInfo(AppleSubscriptionInfoResponse response) { }

	internal AppleSubscriptionInfoResponse DeserializeAppleSubscriptionInfoResponse(Dictionary<string, object> data) { }

	private Nullable<AppleOfferInfoResponse> GetIntroductoryOffer(Dictionary<string, object> data) { }

	private List<AppleOfferInfoResponse> GetPromotionalOffers(Dictionary<string, object> data) { }

}
