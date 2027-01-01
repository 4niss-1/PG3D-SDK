namespace UnityEngine.UIElements;

public class TextField
{
	private class TextInput
	{

		public bool multiline
		{
			 get { } //Length: 96
			 set { } //Length: 575
		}

		private TextField parentTextField
		{
			 get { } //Length: 113
		}

		public TextInput() { }

		public bool get_multiline() { }

		private TextField get_parentTextField() { }

		public void set_multiline(bool value) { }

		protected override string StringToValue(string str) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits
	{
		private static readonly UxmlStringAttributeDescription k_Value; //Field offset: 0x0
		private UxmlBoolAttributeDescription m_Multiline; //Field offset: 0x120

		private static UxmlTraits() { }

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	internal static readonly BindingId multilineProperty; //Field offset: 0x0
	public static readonly string ussClassName; //Field offset: 0x98
	public static readonly string labelUssClassName; //Field offset: 0xA0
	public static readonly string inputUssClassName; //Field offset: 0xA8

	[CreateProperty]
	public bool multiline
	{
		 get { } //Length: 108
		 set { } //Length: 373
	}

	private TextInput textInput
	{
		 get { } //Length: 122
	}

	public override string value
	{
		 get { } //Length: 57
		 set { } //Length: 174
	}

	private static TextField() { }

	public TextField() { }

	public TextField(string label) { }

	public TextField(string label, int maxLength, bool multiline, bool isPasswordField, char maskChar) { }

	public bool get_multiline() { }

	private TextInput get_textInput() { }

	public override string get_value() { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(FocusOutEvent)})]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	internal override void OnViewDataReady() { }

	public void set_multiline(bool value) { }

	public override void set_value(string value) { }

	public override void SetValueWithoutNotify(string newValue) { }

	protected override string StringToValue(string str) { }

	internal override void UpdateTextFromValue() { }

	protected override string ValueToString(string value) { }

}
