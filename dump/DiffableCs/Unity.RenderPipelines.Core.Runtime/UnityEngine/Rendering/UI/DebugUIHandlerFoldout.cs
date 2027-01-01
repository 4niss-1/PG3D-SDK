namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerFoldout : DebugUIHandlerWidget
{
	private const float k_FoldoutXOffset; //Field offset: 0x0
	private const float k_XOffset; //Field offset: 0x0
	public Text nameLabel; //Field offset: 0x60
	public UIFoldout valueToggle; //Field offset: 0x68
	private Foldout m_Field; //Field offset: 0x70
	private DebugUIHandlerContainer m_Container; //Field offset: 0x78

	public DebugUIHandlerFoldout() { }

	public override DebugUIHandlerWidget Next() { }

	public override void OnAction() { }

	public override void OnDecrement(bool fast) { }

	public override void OnDeselection() { }

	public override void OnIncrement(bool fast) { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	internal override void SetWidget(Widget widget) { }

	private void UpdateValue() { }

}
