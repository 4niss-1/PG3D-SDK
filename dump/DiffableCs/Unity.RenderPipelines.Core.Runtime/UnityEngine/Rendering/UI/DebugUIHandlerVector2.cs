namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerVector2 : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	public UIFoldout valueToggle; //Field offset: 0x68
	public DebugUIHandlerIndirectFloatField fieldX; //Field offset: 0x70
	public DebugUIHandlerIndirectFloatField fieldY; //Field offset: 0x78
	private Vector2Field m_Field; //Field offset: 0x80
	private DebugUIHandlerContainer m_Container; //Field offset: 0x88

	public DebugUIHandlerVector2() { }

	[CompilerGenerated]
	private float <SetupSettings>b__8_0() { }

	[CompilerGenerated]
	private float <SetupSettings>b__8_1() { }

	[CompilerGenerated]
	private float <SetupSettings>b__8_2() { }

	[CompilerGenerated]
	private float <SetWidget>b__6_0() { }

	[CompilerGenerated]
	private void <SetWidget>b__6_1(float x) { }

	[CompilerGenerated]
	private float <SetWidget>b__6_2() { }

	[CompilerGenerated]
	private void <SetWidget>b__6_3(float x) { }

	public override DebugUIHandlerWidget Next() { }

	public override void OnAction() { }

	public override void OnDecrement(bool fast) { }

	public override void OnDeselection() { }

	public override void OnIncrement(bool fast) { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	private void SetupSettings(DebugUIHandlerIndirectFloatField field) { }

	private void SetValue(float v, bool x = false, bool y = false) { }

	internal override void SetWidget(Widget widget) { }

}
