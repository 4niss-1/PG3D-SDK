namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerUIntField : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	public Text valueLabel; //Field offset: 0x68
	private UIntField m_Field; //Field offset: 0x70

	public DebugUIHandlerUIntField() { }

	private void ChangeValue(bool fast, int multiplier) { }

	public override void OnDecrement(bool fast) { }

	public override void OnDeselection() { }

	public override void OnIncrement(bool fast) { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	internal override void SetWidget(Widget widget) { }

	private void UpdateValueLabel() { }

}
