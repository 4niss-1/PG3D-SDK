namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
public class IntegerField
{
	private class IntegerInput
	{

		protected override string allowedCharacters
		{
			 get { } //Length: 167
		}

		private IntegerField parentIntegerField
		{
			 get { } //Length: 113
		}

		internal IntegerInput() { }

		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, int startValue) { }

		protected override string get_allowedCharacters() { }

		private IntegerField get_parentIntegerField() { }

		protected override int StringToValue(string str) { }

		protected override string ValueToString(int v) { }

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

	private IntegerInput integerInput
	{
		 get { } //Length: 122
	}

	private static IntegerField() { }

	public IntegerField() { }

	public IntegerField(string label, int maxLength = 1000) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, int startValue) { }

	internal override bool CanTryParse(string textString) { }

	private IntegerInput get_integerInput() { }

	protected override int StringToValue(string str) { }

	protected override string ValueToString(int v) { }

}
