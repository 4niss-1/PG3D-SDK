namespace Xsolla.Orders;

internal class CreatePaymentTokenRequest
{
	public class Purchase
	{
		public class Checkout
		{
			public float amount; //Field offset: 0x10
			public string currency; //Field offset: 0x18

			public Checkout(float amount, string currency) { }

		}

		public class Description
		{
			public string value; //Field offset: 0x10

			public Description(string value) { }

		}

		public class Item
		{
			public class Price
			{
				public string amount; //Field offset: 0x10
				public string amount_before_discount; //Field offset: 0x18

				public Price(string amount, string amount_before_discount = null) { }

			}

			public string name; //Field offset: 0x10
			public string image_url; //Field offset: 0x18
			public string description; //Field offset: 0x20
			public Price price; //Field offset: 0x28
			public Nullable<int> quantity; //Field offset: 0x30
			public Nullable<bool> is_bonus; //Field offset: 0x38

			public Item(string name, Price price, string image_url = null, string description = null, Nullable<int> quantity = null, Nullable<bool> is_bonus = null) { }

		}

		public Item[] items; //Field offset: 0x10
		public Description description; //Field offset: 0x18
		public Checkout checkout; //Field offset: 0x20

		public Purchase(Checkout checkout, Description description) { }

		public Purchase(Checkout checkout, Item[] items) { }

	}

	public class Settings
	{
		public string return_url; //Field offset: 0x10
		public PayStationUI ui; //Field offset: 0x18
		public RedirectPolicy redirect_policy; //Field offset: 0x20
		public string currency; //Field offset: 0x28
		public string locale; //Field offset: 0x30
		public Nullable<bool> sandbox; //Field offset: 0x38
		public string external_id; //Field offset: 0x40
		public Nullable<int> payment_method; //Field offset: 0x48

		public Settings() { }

	}

	public Settings settings; //Field offset: 0x10
	public object custom_parameters; //Field offset: 0x18
	public Purchase purchase; //Field offset: 0x20

	public CreatePaymentTokenRequest(Purchase purchase, Settings settings, object custom_parameters) { }

}
