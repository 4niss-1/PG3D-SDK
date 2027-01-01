namespace UnityEngine.Purchasing.Models;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePurchase : IGooglePurchase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<AndroidJavaObject, ProductDescription> <>9__35_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ProductDescription, string> <>9__35_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ProductDescription <.ctor>b__35_0(AndroidJavaObject productDetails) { }

		[NullableContext(0)]
		internal string <.ctor>b__35_1(ProductDescription productDescription) { }

	}

	[CompilerGenerated]
	private readonly bool <isAcknowledged>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <purchaseState>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly List<string> <skus>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <orderId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <receipt>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <signature>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <originalJson>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <purchaseToken>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <obfuscatedAccountId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <obfuscatedProfileId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IEnumerable<ProductDescription> <productDescriptions>k__BackingField; //Field offset: 0x58

	public bool isAcknowledged
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public string obfuscatedAccountId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public string obfuscatedProfileId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public string orderId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public string originalJson
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEnumerable<ProductDescription> productDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int purchaseState
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string purchaseToken
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string receipt
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string signature
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public string sku
	{
		[NullableContext(2)]
		 get { } //Length: 58
	}

	public List<string> skus
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal GooglePurchase(AndroidJavaObject purchase, IEnumerable<AndroidJavaObject> productDetailsEnum) { }

	[CompilerGenerated]
	public bool get_isAcknowledged() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_obfuscatedAccountId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_obfuscatedProfileId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_orderId() { }

	[CompilerGenerated]
	public string get_originalJson() { }

	[CompilerGenerated]
	public IEnumerable<ProductDescription> get_productDescriptions() { }

	[CompilerGenerated]
	public int get_purchaseState() { }

	[CompilerGenerated]
	public string get_purchaseToken() { }

	[CompilerGenerated]
	public string get_receipt() { }

	[CompilerGenerated]
	public string get_signature() { }

	[NullableContext(2)]
	public string get_sku() { }

	[CompilerGenerated]
	public List<string> get_skus() { }

	public virtual bool IsAcknowledged() { }

	public virtual bool IsPending() { }

	public virtual bool IsPurchased() { }

}
