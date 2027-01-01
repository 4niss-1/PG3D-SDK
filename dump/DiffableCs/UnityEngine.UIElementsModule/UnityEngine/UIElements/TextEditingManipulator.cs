namespace UnityEngine.UIElements;

internal class TextEditingManipulator
{
	private readonly TextElement m_TextElement; //Field offset: 0x10
	private TextEditorEventHandler m_TouchScreenEditingEventHandler; //Field offset: 0x18
	private TextEditorEventHandler m_KeyboardEditingEventHandler; //Field offset: 0x20
	internal TextEditingUtilities editingUtilities; //Field offset: 0x28
	private IVisualElementScheduledItem m_HardwareKeyboardPoller; //Field offset: 0x30

	private bool keyboardCanBeUsed
	{
		 get { } //Length: 101
	}

	internal TextEditorEventHandler keyboardEditingEventHandler
	{
		 get { } //Length: 5
		 set { } //Length: 113
	}

	private bool touchScreenCanBeUsed
	{
		 get { } //Length: 104
	}

	internal TextEditorEventHandler touchScreenEditingEventHandler
	{
		 get { } //Length: 5
		 set { } //Length: 113
	}

	private bool touchScreenTextFieldChanged
	{
		 get { } //Length: 254
	}

	public TextEditingManipulator(TextElement textElement) { }

	[CompilerGenerated]
	private void <OnFocusInEvent>b__21_0() { }

	private bool get_keyboardCanBeUsed() { }

	internal TextEditorEventHandler get_keyboardEditingEventHandler() { }

	private bool get_touchScreenCanBeUsed() { }

	internal TextEditorEventHandler get_touchScreenEditingEventHandler() { }

	private bool get_touchScreenTextFieldChanged() { }

	internal void HandleEventBubbleUp(EventBase evt) { }

	private void OnFocusInEvent() { }

	private void OnFocusOutEvent() { }

	public void Reset() { }

	internal void set_keyboardEditingEventHandler(TextEditorEventHandler value) { }

	internal void set_touchScreenEditingEventHandler(TextEditorEventHandler value) { }

	private void UpdateTextEditorEventHandler() { }

}
