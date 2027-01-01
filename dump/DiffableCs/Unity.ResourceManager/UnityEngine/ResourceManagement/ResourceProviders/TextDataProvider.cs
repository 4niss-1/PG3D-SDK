namespace UnityEngine.ResourceManagement.ResourceProviders;

[DisplayName("Text Data Provider")]
public class TextDataProvider : ResourceProviderBase
{
	internal class InternalOp
	{
		private TextDataProvider m_Provider; //Field offset: 0x10
		private UnityWebRequestAsyncOperation m_RequestOperation; //Field offset: 0x18
		private WebRequestQueueOperation m_RequestQueueOperation; //Field offset: 0x20
		private ProvideHandle m_PI; //Field offset: 0x28
		private bool m_IgnoreFailures; //Field offset: 0x40
		private bool m_Complete; //Field offset: 0x41
		private int m_Timeout; //Field offset: 0x44

		public InternalOp() { }

		[CompilerGenerated]
		private void <SendWebRequest>b__13_0(UnityWebRequestAsyncOperation asyncOperation) { }

		protected void CompleteOperation(string text, Exception exception) { }

		private object ConvertText(string text) { }

		private float GetPercentComplete() { }

		private void RequestOperation_completed(AsyncOperation op) { }

		protected virtual void SendWebRequest(string path) { }

		public void Start(ProvideHandle provideHandle, TextDataProvider rawProvider) { }

		private bool WaitForCompletionHandler() { }

	}

	[CompilerGenerated]
	private bool <IgnoreFailures>k__BackingField; //Field offset: 0x20

	public bool IgnoreFailures
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TextDataProvider() { }

	public virtual object Convert(Type type, string text) { }

	[CompilerGenerated]
	public bool get_IgnoreFailures() { }

	public override void Provide(ProvideHandle provideHandle) { }

	[CompilerGenerated]
	public void set_IgnoreFailures(bool value) { }

}
