namespace UnityEngine.Windows.Speech;

public sealed class DictationRecognizer
{
	public delegate DictationCompletedDelegate
	{

		public DictationCompletedDelegate(object object, nint method) { }

		public virtual void Invoke(DictationCompletionCause cause) { }

	}

	public delegate DictationErrorHandler
	{

		public DictationErrorHandler(object object, nint method) { }

		public virtual void Invoke(string error, int hresult) { }

	}

	public delegate DictationHypothesisDelegate
	{

		public DictationHypothesisDelegate(object object, nint method) { }

		public virtual void Invoke(string text) { }

	}

	public delegate DictationResultDelegate
	{

		public DictationResultDelegate(object object, nint method) { }

		public virtual void Invoke(string text, ConfidenceLevel confidence) { }

	}

	private nint m_Recognizer; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private DictationHypothesisDelegate DictationHypothesis; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private DictationResultDelegate DictationResult; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private DictationCompletedDelegate DictationComplete; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private DictationErrorHandler DictationError; //Field offset: 0x30

	[RequiredByNativeCode]
	private void DictationRecognizer_InvokeCompletedEvent(DictationCompletionCause cause) { }

	[RequiredByNativeCode]
	private void DictationRecognizer_InvokeErrorEvent(string error, int hresult) { }

	[RequiredByNativeCode]
	private void DictationRecognizer_InvokeHypothesisGeneratedEvent(nint keyword, int keywordLength) { }

	[RequiredByNativeCode]
	private void DictationRecognizer_InvokeResultGeneratedEvent(nint keyword, int keywordLength, ConfidenceLevel minimumConfidence) { }

}
