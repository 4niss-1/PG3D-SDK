namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DeepLinkCheckoutSignal : IDeepLinkCheckoutSignal, IDisposable
{
	private readonly TaskCompletionSource<string> m_Tcs; //Field offset: 0x10
	private readonly string m_SchemePrefix; //Field offset: 0x18
	private readonly Action<string> m_Handler; //Field offset: 0x20
	private bool m_Disposed; //Field offset: 0x28

	public Task<string> Task
	{
		 get { } //Length: 61
	}

	private DeepLinkCheckoutSignal(string scheme) { }

	public void Dispose() { }

	public Task<string> get_Task() { }

	private void OnDeepLink(string url) { }

	[NullableContext(2)]
	internal static DeepLinkCheckoutSignal StartIfConfigured(string scheme) { }

}
