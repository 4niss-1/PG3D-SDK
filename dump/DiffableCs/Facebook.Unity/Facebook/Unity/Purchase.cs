namespace Facebook.Unity;

public class Purchase
{
	[CompilerGenerated]
	private string <DeveloperPayload>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsConsumed>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <PaymentActionType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <PaymentID>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <ProductID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <PurchasePlatform>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private CurrencyAmount <PurchasePrice>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private DateTime <PurchaseTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <PurchaseToken>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <SignedRequest>k__BackingField; //Field offset: 0x58

	public string DeveloperPayload
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsConsumed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string PaymentActionType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string PaymentID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string ProductID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string PurchasePlatform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CurrencyAmount PurchasePrice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DateTime PurchaseTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public string PurchaseToken
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string SignedRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal Purchase(string developerPayload, bool isConsumed, string paymentActionType, string paymentID, string productID, string purchasePlatform, IDictionary<string, object> purchasePrice, long purchaseTime, string purchaseToken, string signedRequest) { }

	[CompilerGenerated]
	public string get_DeveloperPayload() { }

	[CompilerGenerated]
	public bool get_IsConsumed() { }

	[CompilerGenerated]
	public string get_PaymentActionType() { }

	[CompilerGenerated]
	public string get_PaymentID() { }

	[CompilerGenerated]
	public string get_ProductID() { }

	[CompilerGenerated]
	public string get_PurchasePlatform() { }

	[CompilerGenerated]
	public CurrencyAmount get_PurchasePrice() { }

	[CompilerGenerated]
	public DateTime get_PurchaseTime() { }

	[CompilerGenerated]
	public string get_PurchaseToken() { }

	[CompilerGenerated]
	public string get_SignedRequest() { }

	[CompilerGenerated]
	private void set_DeveloperPayload(string value) { }

	[CompilerGenerated]
	private void set_PaymentActionType(string value) { }

	[CompilerGenerated]
	private void set_PaymentID(string value) { }

	[CompilerGenerated]
	private void set_ProductID(string value) { }

	[CompilerGenerated]
	private void set_PurchasePlatform(string value) { }

	[CompilerGenerated]
	private void set_PurchasePrice(CurrencyAmount value) { }

	[CompilerGenerated]
	private void set_PurchaseTime(DateTime value) { }

	[CompilerGenerated]
	private void set_PurchaseToken(string value) { }

	[CompilerGenerated]
	private void set_SignedRequest(string value) { }

	public override string ToString() { }

}
