namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerIndirectToggle : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	public Toggle valueToggle; //Field offset: 0x68
	public Image checkmarkImage; //Field offset: 0x70
	public Func<int, bool> getter; //Field offset: 0x78
	public Action<int, bool> setter; //Field offset: 0x80
	internal int index; //Field offset: 0x88

	public DebugUIHandlerIndirectToggle() { }

	public void Init() { }

	public override void OnAction() { }

	public override void OnDeselection() { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	private void OnToggleValueChanged(bool value) { }

	internal void UpdateValueLabel() { }

}
