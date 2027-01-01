namespace UnityEngine.UIElements;

public class UnsignedLongField
{
	private class UnsignedLongInput
	{

		protected override string allowedCharacters
		{
			 get { } //Length: 167
		}

		private UnsignedLongField parentUnsignedLongField
		{
			 get { } //Length: 113
		}

		internal UnsignedLongInput() { }

		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, ulong startValue) { }

		private ulong ClampToMinMaxULongValue(long niceDelta, ulong value) { }

		protected override string get_allowedCharacters() { }

		private UnsignedLongField get_parentUnsignedLongField() { }

		protected override ulong StringToValue(string str) { }

		protected override string ValueToString(ulong v) { }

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

	private UnsignedLongInput unsignedLongInput
	{
		 get { } //Length: 122
	}

	private static UnsignedLongField() { }

	public UnsignedLongField() { }

	public UnsignedLongField(string label, int maxLength = 1000) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, ulong startValue) { }

	internal override bool CanTryParse(string textString) { }

	private UnsignedLongInput get_unsignedLongInput() { }

	protected override ulong StringToValue(string str) { }

	protected override string ValueToString(ulong v) { }

}
