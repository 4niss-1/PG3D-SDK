namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
internal class AppleOrderInfo : OrderInfo, IAppleOrderInfo
{
	[Nullable(1)]
	private IAppleAppReceiptViewer m_ReceiptViewer; //Field offset: 0x28
	[CompilerGenerated]
	private string <OriginalTransactionID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private OwnershipType <OwnershipType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(1)]
	private string <StoreName>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Nullable<Guid> <AppAccountToken>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <jwsRepresentation>k__BackingField; //Field offset: 0x60

	public Nullable<Guid> AppAccountToken
	{
		[CompilerGenerated]
		 get { } //Length: 17
		[CompilerGenerated]
		 set { } //Length: 14
	}

	public string AppReceipt
	{
		 get { } //Length: 70
	}

	public string jwsRepresentation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string OriginalTransactionID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public OwnershipType OwnershipType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Nullable(1)]
	public string StoreName
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	[NullableContext(1)]
	public AppleOrderInfo(string transactionID, string storeName, IAppleAppReceiptViewer appReceiptViewer, string originalTransactionID, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws) { }

	[CompilerGenerated]
	public Nullable<Guid> get_AppAccountToken() { }

	public string get_AppReceipt() { }

	[CompilerGenerated]
	public string get_jwsRepresentation() { }

	[CompilerGenerated]
	public string get_OriginalTransactionID() { }

	[CompilerGenerated]
	public OwnershipType get_OwnershipType() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_StoreName() { }

	[CompilerGenerated]
	public void set_AppAccountToken(Nullable<Guid> value) { }

	[CompilerGenerated]
	public void set_jwsRepresentation(string value) { }

	[CompilerGenerated]
	public void set_OriginalTransactionID(string value) { }

	[CompilerGenerated]
	public void set_OwnershipType(OwnershipType value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_StoreName(string value) { }

}
