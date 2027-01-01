//Type is in global namespace

public class MaxSdkiOS : MaxSdkBase
{
	private delegate ALUnityBackgroundCallback
	{

		public ALUnityBackgroundCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string args, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string args) { }

	}


	private static MaxSdkiOS() { }

	public MaxSdkiOS() { }

}
