namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerToggle : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	public Toggle valueToggle; //Field offset: 0x68
	public Image checkmarkImage; //Field offset: 0x70
	protected internal BoolField m_Field; //Field offset: 0x78

	public DebugUIHandlerToggle() { }

	public override void OnAction() { }

	public override void OnDeselection() { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	private void OnToggleValueChanged(bool value) { }

	internal override void SetWidget(Widget widget) { }

	protected internal virtual void UpdateValueLabel() { }

}
