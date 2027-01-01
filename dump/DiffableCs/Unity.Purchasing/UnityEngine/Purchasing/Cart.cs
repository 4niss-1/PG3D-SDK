namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
public class Cart : ICart
{
	private readonly HashSet<CartItem> m_CartItems; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<CartItem> m_CachedItemsList; //Field offset: 0x18

	public Cart(CartItem cartItem) { }

	public Cart(List<CartItem> cartItemList) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public IReadOnlyList<CartItem> Items() { }

}
