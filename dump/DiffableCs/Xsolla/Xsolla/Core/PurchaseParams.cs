namespace Xsolla.Core;

public class PurchaseParams
{
	public string currency; //Field offset: 0x10
	public string locale; //Field offset: 0x18
	public Nullable<int> quantity; //Field offset: 0x20
	public string external_id; //Field offset: 0x28
	public Dictionary<string, object> custom_parameters; //Field offset: 0x30
	public ShippingData shipping_data; //Field offset: 0x38
	public Dictionary<string, object> shipping_method; //Field offset: 0x40

	public PurchaseParams() { }

}
