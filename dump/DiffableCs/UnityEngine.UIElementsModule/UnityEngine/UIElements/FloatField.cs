namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
public class FloatField
{
	private class FloatInput
	{

		protected override string allowedCharacters
		{
			 get { } //Length: 166
		}

		private FloatField parentFloatField
		{
			 get { } //Length: 113
		}

		internal FloatInput() { }

		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue) { }

		protected override string get_allowedCharacters() { }

		private FloatField get_parentFloatField() { }

		protected override float StringToValue(string str) { }

		protected override string ValueToString(float v) { }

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

	private FloatInput floatInput
	{
		 get { } //Length: 122
	}

	private static FloatField() { }

	public FloatField() { }

	public FloatField(string label, int maxLength = 1000) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue) { }

	internal override bool CanTryParse(string textString) { }

	private FloatInput get_floatInput() { }

	protected override float StringToValue(string str) { }

	internal override void UpdateValueFromText() { }

	protected override string ValueToString(float v) { }

}
