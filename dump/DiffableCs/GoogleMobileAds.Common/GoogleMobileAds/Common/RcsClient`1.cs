namespace GoogleMobileAds.Common;

public abstract class RcsClient`1 : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <PostRequest>c__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal UnityWebRequest <uwr>__0; //Field offset: 0x0
		internal string url; //Field offset: 0x0
		internal string jspbPayload; //Field offset: 0x0
		internal byte[] <bodyRaw>__1; //Field offset: 0x0
		internal object $current; //Field offset: 0x0
		internal bool $disposing; //Field offset: 0x0
		internal int $PC; //Field offset: 0x0

		private object System.Collections.Generic.IEnumerator<object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <PostRequest>c__Iterator0() { }

		private void <>__Finally0() { }

		[DebuggerHidden]
		public void Dispose() { }

		public bool MoveNext() { }

		[DebuggerHidden]
		public void Reset() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

	}

	private class BypassCertificateHandler : CertificateHandler
	{

		public BypassCertificateHandler() { }

		protected override bool ValidateCertificate(byte[] certificateData) { }

	}

	private const string ProdRcsUrl; //Field offset: 0x0
	internal static readonly Queue<TReport> _queue; //Field offset: 0x0
	private static readonly object _queueLock; //Field offset: 0x0
	private float _timeOfNextBatch; //Field offset: 0x0

	protected virtual int CountThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	protected virtual float TimeThresholdInSeconds
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	private static RcsClient`1() { }

	protected RcsClient`1() { }

	protected void Enqueue(TReport item) { }

	[CompilerGenerated]
	protected virtual int get_CountThreshold() { }

	[CompilerGenerated]
	protected virtual float get_TimeThresholdInSeconds() { }

	protected string GetEpochMillis() { }

	private void OnApplicationQuit() { }

	[DebuggerHidden]
	private IEnumerator PostRequest(string url, string jspbPayload) { }

	internal void ProcessAndSendBatch() { }

	private void ResetBatchTimer() { }

	protected abstract void SendBatch(List<TReport> batch) { }

	protected void SendToRcs(string jspbPayload) { }

	private void Start() { }

	private void Update() { }

}
