namespace UnityEngine.UIElements;

public class UnsignedIntegerField
{
	private class UnsignedIntegerInput
	{

		protected override string allowedCharacters
		{
			 get { } //Length: 167
		}

		private UnsignedIntegerField parentUnsignedIntegerField
		{
			 get { } //Length: 113
		}

		internal UnsignedIntegerInput() { }

		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, uint startValue) { }

		protected override string get_allowedCharacters() { }

		private UnsignedIntegerField get_parentUnsignedIntegerField() { }

		protected override uint StringToValue(string str) { }

		protected override string ValueToString(uint v) { }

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

	private UnsignedIntegerInput integerInput
	{
		 get { } //Length: 122
	}

	private static UnsignedIntegerField() { }

	public UnsignedIntegerField() { }

	public UnsignedIntegerField(string label, int maxLength = 1000) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, uint startValue) { }

	internal override bool CanTryParse(string textString) { }

	private UnsignedIntegerInput get_integerInput() { }

	protected override uint StringToValue(string str) { }

	protected override string ValueToString(uint v) { }

}
