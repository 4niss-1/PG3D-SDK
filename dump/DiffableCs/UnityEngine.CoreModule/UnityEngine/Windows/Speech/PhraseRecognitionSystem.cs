namespace UnityEngine.Windows.Speech;

public static class PhraseRecognitionSystem
{
	public delegate ErrorDelegate
	{

		public ErrorDelegate(object object, nint method) { }

		public virtual void Invoke(SpeechError errorCode) { }

	}

	public delegate StatusDelegate
	{

		public StatusDelegate(object object, nint method) { }

		public virtual void Invoke(SpeechSystemStatus status) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static ErrorDelegate OnError; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static StatusDelegate OnStatusChanged; //Field offset: 0x8

	[RequiredByNativeCode]
	private static void PhraseRecognitionSystem_InvokeErrorEvent(SpeechError errorCode) { }

	[RequiredByNativeCode]
	private static void PhraseRecognitionSystem_InvokeStatusChangedEvent(SpeechSystemStatus status) { }

}
