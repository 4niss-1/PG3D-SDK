namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class ProductFetchRequest
{
	[CompilerGenerated]
	private readonly ReadOnlyCollection<ProductDefinition> <RequestedProducts>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Action<List<Product>> <SuccessAction>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Action<List<ProductDefinition>, string> <FailureAction>k__BackingField; //Field offset: 0x20

	internal Action<List<ProductDefinition>, string> FailureAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal ReadOnlyCollection<ProductDefinition> RequestedProducts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal Action<List<Product>> SuccessAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal ProductFetchRequest(ReadOnlyCollection<ProductDefinition> products, Action<List<Product>> fetchSuccessAction, Action<List<ProductDefinition>, string> fetchFailureAction) { }

	[CompilerGenerated]
	internal Action<List<ProductDefinition>, string> get_FailureAction() { }

	[CompilerGenerated]
	internal ReadOnlyCollection<ProductDefinition> get_RequestedProducts() { }

	[CompilerGenerated]
	internal Action<List<Product>> get_SuccessAction() { }

}
