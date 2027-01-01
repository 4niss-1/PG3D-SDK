namespace UnityEngine.UIElements;

public class SliderInt
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits
	{
		private UxmlIntAttributeDescription m_LowValue; //Field offset: 0xA0
		private UxmlIntAttributeDescription m_HighValue; //Field offset: 0xA8
		private UxmlIntAttributeDescription m_PageSize; //Field offset: 0xB0
		private UxmlBoolAttributeDescription m_ShowInputField; //Field offset: 0xB8
		private UxmlEnumAttributeDescription<SliderDirection> m_Direction; //Field offset: 0xC0
		private UxmlBoolAttributeDescription m_Inverted; //Field offset: 0xC8

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x8
	public static readonly string inputUssClassName; //Field offset: 0x10

	public override float pageSize
	{
		 get { } //Length: 57
		 set { } //Length: 142
	}

	private static SliderInt() { }

	public SliderInt() { }

	public SliderInt(string label, int start = 0, int end = 10, SliderDirection direction = 0, float pageSize = 0) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, int startValue) { }

	internal override void ComputeValueAndDirectionFromClick(float sliderLength, float dragElementLength, float dragElementPos, float dragElementLastPos) { }

	internal override void ComputeValueFromKey(SliderKey<int> sliderKey, bool isShift) { }

	public override float get_pageSize() { }

	internal override int ParseStringToValue(string previousValue, string newValue) { }

	public override void set_pageSize(float value) { }

	internal override int SliderLerpUnclamped(int a, int b, float interpolant) { }

	internal override float SliderNormalizeValue(int currentValue, int lowerValue, int higherValue) { }

	internal override int SliderRange() { }

}
