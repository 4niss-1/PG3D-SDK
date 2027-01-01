namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ApplicationDeepLinkSource : IDeepLinkSource
{

	public event Action<string> DeepLinkActivated
	{
		 add { } //Length: 73
		 remove { } //Length: 73
	}

	[Nullable(2)]
	public string LaunchUrl
	{
		[NullableContext(2)]
		 get { } //Length: 113
	}

	public ApplicationDeepLinkSource() { }

	public void add_DeepLinkActivated(Action<string> value) { }

	[NullableContext(2)]
	public string get_LaunchUrl() { }

	public void remove_DeepLinkActivated(Action<string> value) { }

}
