namespace UnityEngine.UIElements;

public class Slider
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits
	{
		private UxmlFloatAttributeDescription m_LowValue; //Field offset: 0xA0
		private UxmlFloatAttributeDescription m_HighValue; //Field offset: 0xA8
		private UxmlFloatAttributeDescription m_PageSize; //Field offset: 0xB0
		private UxmlBoolAttributeDescription m_ShowInputField; //Field offset: 0xB8
		private UxmlEnumAttributeDescription<SliderDirection> m_Direction; //Field offset: 0xC0
		private UxmlBoolAttributeDescription m_Inverted; //Field offset: 0xC8

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x8
	public static readonly string inputUssClassName; //Field offset: 0x10

	private static Slider() { }

	public Slider() { }

	public Slider(float start, float end, SliderDirection direction = 0, float pageSize = 0) { }

	public Slider(string label, float start = 0, float end = 10, SliderDirection direction = 0, float pageSize = 0) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue) { }

	internal override void ComputeValueFromKey(SliderKey<float> sliderKey, bool isShift) { }

	internal override float ParseStringToValue(string previousValue, string newValue) { }

	internal override float SliderLerpUnclamped(float a, float b, float interpolant) { }

	internal override float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue) { }

	internal override float SliderRange() { }

}
