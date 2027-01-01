namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
public class LongField
{
	private class LongInput
	{

		protected override string allowedCharacters
		{
			 get { } //Length: 167
		}

		private LongField parentLongField
		{
			 get { } //Length: 113
		}

		internal LongInput() { }

		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, long startValue) { }

		private long ClampMinMaxLongValue(long niceDelta, long value) { }

		protected override string get_allowedCharacters() { }

		private LongField get_parentLongField() { }

		protected override long StringToValue(string str) { }

		protected override string ValueToString(long v) { }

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

	private LongInput longInput
	{
		 get { } //Length: 122
	}

	private static LongField() { }

	public LongField() { }

	public LongField(string label, int maxLength = 1000) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, long startValue) { }

	internal override bool CanTryParse(string textString) { }

	private LongInput get_longInput() { }

	protected override long StringToValue(string str) { }

	protected override string ValueToString(long v) { }

}
