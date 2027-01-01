namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
public class DoubleField
{
	private class DoubleInput
	{

		protected override string allowedCharacters
		{
			 get { } //Length: 166
		}

		private DoubleField parentDoubleField
		{
			 get { } //Length: 113
		}

		internal DoubleInput() { }

		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, double startValue) { }

		protected override string get_allowedCharacters() { }

		private DoubleField get_parentDoubleField() { }

		protected override double StringToValue(string str) { }

		protected override string ValueToString(double v) { }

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

	private DoubleInput doubleInput
	{
		 get { } //Length: 122
	}

	private static DoubleField() { }

	public DoubleField() { }

	public DoubleField(string label, int maxLength = 1000) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, double startValue) { }

	internal override bool CanTryParse(string textString) { }

	private DoubleInput get_doubleInput() { }

	protected override double StringToValue(string str) { }

	protected override string ValueToString(double v) { }

}
