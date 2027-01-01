namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerValueTuple : DebugUIHandlerWidget
{
	private const float k_XOffset; //Field offset: 0x0
	private static readonly Color k_ZeroColor; //Field offset: 0x0
	public Text nameLabel; //Field offset: 0x60
	public Text valueLabel; //Field offset: 0x68
	protected internal ValueTuple m_Field; //Field offset: 0x70
	protected internal Text[] valueElements; //Field offset: 0x78
	private float m_Timer; //Field offset: 0x80

	private static DebugUIHandlerValueTuple() { }

	public DebugUIHandlerValueTuple() { }

	public override void OnDeselection() { }

	protected override void OnEnable() { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	internal override void SetWidget(Widget widget) { }

	private void Update() { }

	internal virtual void UpdateValueLabels() { }

}
