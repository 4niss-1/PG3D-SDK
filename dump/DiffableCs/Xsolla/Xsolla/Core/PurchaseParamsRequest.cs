namespace Xsolla.Core;

internal class PurchaseParamsRequest
{
	public class Settings
	{
		public string external_id; //Field offset: 0x10
		public string return_url; //Field offset: 0x18
		public PayStationUI ui; //Field offset: 0x20
		public RedirectPolicy redirect_policy; //Field offset: 0x28

		public Settings() { }

	}

	public bool sandbox; //Field offset: 0x10
	public Settings settings; //Field offset: 0x18
	public Dictionary<string, object> custom_parameters; //Field offset: 0x20
	public string currency; //Field offset: 0x28
	public string locale; //Field offset: 0x30
	public Nullable<int> quantity; //Field offset: 0x38
	public ShippingData shipping_data; //Field offset: 0x40
	public Dictionary<string, object> shipping_method; //Field offset: 0x48

	public PurchaseParamsRequest() { }

}
