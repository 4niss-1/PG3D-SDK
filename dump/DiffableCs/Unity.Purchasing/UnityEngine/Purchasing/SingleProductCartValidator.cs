namespace UnityEngine.Purchasing;

public class SingleProductCartValidator : ICartValidator
{

	public SingleProductCartValidator() { }

	[NullableContext(1)]
	public void Validate(ICart cart) { }

}
