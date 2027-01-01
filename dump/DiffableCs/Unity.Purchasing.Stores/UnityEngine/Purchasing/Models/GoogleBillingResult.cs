namespace UnityEngine.Purchasing.Models;

internal class GoogleBillingResult : IGoogleBillingResult
{
	[CompilerGenerated]
	private readonly GoogleBillingResponseCode <responseCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <debugMessage>k__BackingField; //Field offset: 0x18

	public string debugMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GoogleBillingResponseCode responseCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	internal GoogleBillingResult(AndroidJavaObject billingResult) { }

	[CompilerGenerated]
	public string get_debugMessage() { }

	[CompilerGenerated]
	public GoogleBillingResponseCode get_responseCode() { }

}
