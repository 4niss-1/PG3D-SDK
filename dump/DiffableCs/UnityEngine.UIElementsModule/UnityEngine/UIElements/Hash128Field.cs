namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
public class Hash128Field
{
	private class Hash128Input
	{

		protected string allowedCharacters
		{
			 get { } //Length: 44
		}

		internal Hash128Input() { }

		internal override bool AcceptCharacter(char c) { }

		protected string get_allowedCharacters() { }

		internal static Hash128 Parse(string str) { }

		protected override Hash128 StringToValue(string str) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits
	{

		public UxmlTraits() { }

	}

	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x8
	public static readonly string inputUssClassName; //Field offset: 0x10

	public override Hash128 value
	{
		 get { } //Length: 92
		 set { } //Length: 185
	}

	private static Hash128Field() { }

	public Hash128Field() { }

	public Hash128Field(string label, int maxLength = -1) { }

	public override Hash128 get_value() { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(FocusOutEvent)})]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	public override void set_value(Hash128 value) { }

	public override void SetValueWithoutNotify(Hash128 newValue) { }

	protected override Hash128 StringToValue(string str) { }

	internal override void UpdateTextFromValue() { }

	internal override void UpdateValueFromText() { }

	protected override string ValueToString(Hash128 value) { }

}
