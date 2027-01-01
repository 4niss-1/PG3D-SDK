namespace UnityEngine.Purchasing;

[NullableContext(1)]
internal interface IDeepLinkSource
{

	public event Action<string> DeepLinkActivated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[Nullable(2)]
	public string LaunchUrl
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_DeepLinkActivated(Action<string> value) { }

	[NullableContext(2)]
	public string get_LaunchUrl() { }

	[CompilerGenerated]
	public void remove_DeepLinkActivated(Action<string> value) { }

}
