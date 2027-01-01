namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerButton : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	private Button m_Field; //Field offset: 0x68

	public DebugUIHandlerButton() { }

	public override void OnAction() { }

	public override void OnDeselection() { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	internal override void SetWidget(Widget widget) { }

}
