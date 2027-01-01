namespace Sentry.Unity;

public class SentryUserFeedback : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <HideFormAndCaptureFeedback>d__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SentryUserFeedback <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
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
		public <HideFormAndCaptureFeedback>d__12(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private GameObject _feedbackForm; //Field offset: 0x20
	[SerializeField]
	private GameObject _openFeedbackButton; //Field offset: 0x28
	[SerializeField]
	private Button _sendFeedbackButton; //Field offset: 0x30
	[SerializeField]
	private InputField _name; //Field offset: 0x38
	[SerializeField]
	private InputField _email; //Field offset: 0x40
	[SerializeField]
	private InputField _description; //Field offset: 0x48
	[SerializeField]
	private Toggle _addScreenshot; //Field offset: 0x50

	public SentryUserFeedback() { }

	private void Awake() { }

	[IteratorStateMachine(typeof(<HideFormAndCaptureFeedback>d__12))]
	private IEnumerator HideFormAndCaptureFeedback() { }

	private void ResetFormInputs() { }

	public void ResetUserFeedback() { }

	public void SendFeedback() { }

	public void ShowFeedbackForm() { }

	private void Update() { }

}
