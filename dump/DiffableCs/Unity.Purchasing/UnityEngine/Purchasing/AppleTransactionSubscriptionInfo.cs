namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
internal class AppleTransactionSubscriptionInfo : IAppleTransactionSubscriptionInfo
{
	[CompilerGenerated]
	private readonly OfferType <OfferType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <OfferId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Nullable<bool> <IsFree>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Nullable<DateTime> <ExpirationDate>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Nullable<DateTime> <RevocationDate>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Nullable<DateTime> <PurchaseDate>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly AppleStoreProductType <ProductType>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly string <RenewalProductId>k__BackingField; //Field offset: 0x60

	public Nullable<DateTime> ExpirationDate
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Nullable<bool> IsFree
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OfferType OfferType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public AppleStoreProductType ProductType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Nullable<DateTime> PurchaseDate
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public string RenewalProductId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<DateTime> RevocationDate
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[NullableContext(1)]
	internal AppleTransactionSubscriptionInfo(OfferType offerType, string offerId, Nullable<bool> isFree, Nullable<DateTime> expirationDate, Nullable<DateTime> revocationDate, Nullable<DateTime> purchaseDate, AppleStoreProductType productType, string renewalProductId) { }

	[CompilerGenerated]
	public Nullable<DateTime> get_ExpirationDate() { }

	[CompilerGenerated]
	public Nullable<bool> get_IsFree() { }

	[CompilerGenerated]
	public OfferType get_OfferType() { }

	[CompilerGenerated]
	public AppleStoreProductType get_ProductType() { }

	[CompilerGenerated]
	public Nullable<DateTime> get_PurchaseDate() { }

	[CompilerGenerated]
	public string get_RenewalProductId() { }

	[CompilerGenerated]
	public Nullable<DateTime> get_RevocationDate() { }

}
