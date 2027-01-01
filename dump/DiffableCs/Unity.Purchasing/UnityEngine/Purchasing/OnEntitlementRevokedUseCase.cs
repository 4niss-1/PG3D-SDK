namespace UnityEngine.Purchasing;

internal class OnEntitlementRevokedUseCase : IOnEntitlementRevokedUseCase, IOnEntitlementRevokedCallback
{
	[CompilerGenerated]
	private Action<string> OnEntitlementRevoked; //Field offset: 0x10

	public event Action<string> OnEntitlementRevoked
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	[Preserve]
	internal OnEntitlementRevokedUseCase(IStore storeResponsible) { }

	[CompilerGenerated]
	public void add_OnEntitlementRevoked(Action<string> value) { }

	public void onEntitlementRevoked(string productId) { }

	[CompilerGenerated]
	public void remove_OnEntitlementRevoked(Action<string> value) { }

}
