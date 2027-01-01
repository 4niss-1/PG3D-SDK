namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "payment-providers-response")]
[Preserve]
internal class PaymentProvidersResponse
{
	[CompilerGenerated]
	private readonly List<string> <Providers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <PaymentOptionsPopupEnabled>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "paymentOptionsPopupEnabled", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public bool PaymentOptionsPopupEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "providers", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public List<string> Providers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public PaymentProvidersResponse(List<string> providers, bool paymentOptionsPopupEnabled) { }

	[CompilerGenerated]
	public bool get_PaymentOptionsPopupEnabled() { }

	[CompilerGenerated]
	public List<string> get_Providers() { }

}
