namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerRenderingLayerField : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	public UIFoldout valueToggle; //Field offset: 0x68
	public List<DebugUIHandlerIndirectToggle> toggles; //Field offset: 0x70
	private RenderingLayerField m_Field; //Field offset: 0x78
	private DebugUIHandlerContainer m_Container; //Field offset: 0x80

	public DebugUIHandlerRenderingLayerField() { }

	private bool GetValue(int index) { }

	public override DebugUIHandlerWidget Next() { }

	public override void OnAction() { }

	public override void OnDecrement(bool fast) { }

	public override void OnDeselection() { }

	public override void OnIncrement(bool fast) { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	private void SetValue(int index, bool value) { }

	internal override void SetWidget(Widget widget) { }

}
