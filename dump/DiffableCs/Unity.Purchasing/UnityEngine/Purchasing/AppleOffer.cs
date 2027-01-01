namespace UnityEngine.Purchasing;

internal class AppleOffer : IAppleOffer
{
	[CompilerGenerated]
	private readonly AppleOfferType <OfferType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Identifier>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ApplePaymentMode <PaymentMode>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Nullable<decimal> <Price>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <DisplayPrice>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TimeSpanUnits <Period>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Nullable<SubscriptionPeriodUnit> <PeriodUnit>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Nullable<int> <PeriodNumberOfUnits>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Nullable<int> <PeriodCount>k__BackingField; //Field offset: 0x60

	internal AppleOffer(AppleOfferType offerType, string identifier, ApplePaymentMode paymentMode, Nullable<decimal> price, string displayPrice, TimeSpanUnits period, Nullable<SubscriptionPeriodUnit> periodUnit, Nullable<int> periodNumberOfUnits, Nullable<int> periodCount) { }

}
