namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerFloatField : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	public Text valueLabel; //Field offset: 0x68
	private FloatField m_Field; //Field offset: 0x70

	public DebugUIHandlerFloatField() { }

	private void ChangeValue(bool fast, float multiplier) { }

	public override void OnDecrement(bool fast) { }

	public override void OnDeselection() { }

	public override void OnIncrement(bool fast) { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	internal override void SetWidget(Widget widget) { }

	private void UpdateValueLabel() { }

}
