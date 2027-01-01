namespace UnityEngine.UIElements;

public class RadioButton : BaseBoolField, IGroupBoxOption
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits
	{
		private UxmlStringAttributeDescription m_Text; //Field offset: 0xA0

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x8
	public static readonly string inputUssClassName; //Field offset: 0x10
	public static readonly string checkmarkBackgroundUssClassName; //Field offset: 0x18
	public static readonly string checkmarkUssClassName; //Field offset: 0x20
	public static readonly string textUssClassName; //Field offset: 0x28
	private VisualElement m_CheckmarkBackground; //Field offset: 0x380

	public override bool value
	{
		 get { } //Length: 57
		 set { } //Length: 181
	}

	private static RadioButton() { }

	public RadioButton() { }

	public RadioButton(string label) { }

	public override bool get_value() { }

	protected override void InitLabel() { }

	private void OnOptionAttachToPanel(AttachToPanelEvent evt) { }

	private void OnOptionDetachFromPanel(DetachFromPanelEvent evt) { }

	public override void set_value(bool value) { }

	public override void SetValueWithoutNotify(bool newValue) { }

	protected override void ToggleValue() { }

	private void UnityEngine.UIElements.IGroupBoxOption.SetSelected(bool selected) { }

	private void UpdateCheckmark() { }

	protected override void UpdateMixedValueContent() { }

}
