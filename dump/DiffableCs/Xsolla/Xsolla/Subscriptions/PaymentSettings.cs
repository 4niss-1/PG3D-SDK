namespace Xsolla.Subscriptions;

public class PaymentSettings
{
	public class RedirectPolicy
	{
		public string redirect_conditions; //Field offset: 0x10
		public Nullable<int> delay; //Field offset: 0x18
		public string status_for_manual_redirection; //Field offset: 0x20
		public string redirect_button_caption; //Field offset: 0x28

		public RedirectPolicy() { }

	}

	public class UI
	{
		public class Desktop
		{
			public class Header
			{
				public Nullable<bool> is_visible; //Field offset: 0x10
				public Nullable<bool> visible_logo; //Field offset: 0x12
				public Nullable<bool> visible_name; //Field offset: 0x14
				public string type; //Field offset: 0x18
				public Nullable<bool> close_button; //Field offset: 0x20

				public Header() { }

			}

			public Header header; //Field offset: 0x10

			public Desktop() { }

		}

		public class Mobile
		{
			public class Footer
			{
				public Nullable<bool> is_visible; //Field offset: 0x10

				public Footer() { }

			}

			public class Header
			{
				public Nullable<bool> close_button; //Field offset: 0x10

				public Header() { }

			}

			public string mode; //Field offset: 0x10
			public Footer footer; //Field offset: 0x18
			public Header header; //Field offset: 0x20

			public Mobile() { }

		}

		public class UserAccount
		{
			public class EnableAndOrder
			{
				public bool enable; //Field offset: 0x10
				public int order; //Field offset: 0x14

				public EnableAndOrder() { }

			}

			public EnableAndOrder history; //Field offset: 0x10
			public EnableAndOrder payment_accounts; //Field offset: 0x18
			public EnableAndOrder info; //Field offset: 0x20
			public EnableAndOrder subscriptions; //Field offset: 0x28

			public UserAccount() { }

		}

		public string size; //Field offset: 0x10
		public string theme; //Field offset: 0x18
		public string version; //Field offset: 0x20
		public Desktop desktop; //Field offset: 0x28
		public Mobile mobile; //Field offset: 0x30
		public string license_url; //Field offset: 0x38
		public string mode; //Field offset: 0x40
		public UserAccount user_account; //Field offset: 0x48

		public UI() { }

	}

	public Nullable<bool> sandbox; //Field offset: 0x10
	public UI ui; //Field offset: 0x18
	public string currency; //Field offset: 0x20
	public string locale; //Field offset: 0x28
	public string external_id; //Field offset: 0x30
	public Nullable<int> payment_method; //Field offset: 0x38
	public string return_url; //Field offset: 0x40
	public RedirectPolicy redirect_policy; //Field offset: 0x48

	public PaymentSettings() { }

}
