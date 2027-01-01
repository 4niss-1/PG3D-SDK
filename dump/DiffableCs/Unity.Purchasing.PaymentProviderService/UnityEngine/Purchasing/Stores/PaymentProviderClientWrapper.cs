namespace UnityEngine.Purchasing.Stores;

internal class PaymentProviderClientWrapper : IPaymentProviderClientWrapper
{
	private IPaymentProviderService m_PaymentProviderService; //Field offset: 0x10

	public bool PaymentProviderClientIsAvailable
	{
		 get { } //Length: 9
	}

	public PaymentProviderClientWrapper() { }

	public void CreatePaymentProviderService(IAccessToken accessToken, IEnvironmentId environmentId, ICloudProjectId cloudProjectId, string baseUrl = null) { }

	public bool get_PaymentProviderClientIsAvailable() { }

	public IPaymentProviderService GetPaymentProviderService() { }

}
