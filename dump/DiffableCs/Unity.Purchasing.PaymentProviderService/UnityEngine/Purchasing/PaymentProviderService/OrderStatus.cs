namespace UnityEngine.Purchasing.PaymentProviderService;

internal enum OrderStatus
{
	Created = 0,
	Cancelled = 1,
	Paid = 2,
	Fulfilled = 3,
	Failed = 4,
	Revoked = 5,
	Unknown = 6,
}
