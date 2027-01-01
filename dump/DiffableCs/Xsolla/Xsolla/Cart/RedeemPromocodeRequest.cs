namespace Xsolla.Cart;

internal class RedeemPromocodeRequest
{
	public class Cart
	{
		public string id; //Field offset: 0x10

		public Cart() { }

	}

	public string coupon_code; //Field offset: 0x10
	public Cart cart; //Field offset: 0x18

	public RedeemPromocodeRequest() { }

}
