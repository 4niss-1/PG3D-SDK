namespace UnityEngine.Purchasing;

internal class UnknownPurchasedProductInfo : IPurchasedProductInfo
{

	[Nullable(1)]
	public string productId
	{
		[NullableContext(1)]
		 get { } //Length: 44
	}

	[Nullable(2)]
	public SubscriptionInfo subscriptionInfo
	{
		[NullableContext(2)]
		 get { } //Length: 3
	}

	public UnknownPurchasedProductInfo() { }

	[NullableContext(1)]
	public string get_productId() { }

	[NullableContext(2)]
	public SubscriptionInfo get_subscriptionInfo() { }

}
