namespace UnityEngine.Purchasing;

internal interface IOnEntitlementRevokedUseCase
{

	public event Action<string> OnEntitlementRevoked
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnEntitlementRevoked(Action<string> value) { }

	[CompilerGenerated]
	public void remove_OnEntitlementRevoked(Action<string> value) { }

}
