namespace UnityEngine.Windows.Speech;

public abstract class PhraseRecognizer
{
	public delegate PhraseRecognizedDelegate
	{

		public PhraseRecognizedDelegate(object object, nint method) { }

		public virtual void Invoke(PhraseRecognizedEventArgs args) { }

	}

	protected nint m_Recognizer; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PhraseRecognizedDelegate OnPhraseRecognized; //Field offset: 0x18

	[RequiredByNativeCode]
	private void InvokePhraseRecognizedEvent(nint rawText, int rawTextLength, ConfidenceLevel confidence, SemanticMeaning[] semanticMeanings, long phraseStartFileTime, long phraseDurationTicks) { }

	[RequiredByNativeCode]
	private static SemanticMeaning[] MarshalSemanticMeaning(nint keys, nint values, nint valueSizes, int valueCount) { }

}
