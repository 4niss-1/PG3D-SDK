namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerIndirectFloatField : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	public Text valueLabel; //Field offset: 0x68
	public Func<float> getter; //Field offset: 0x70
	public Action<float> setter; //Field offset: 0x78
	public Func<float> incStepGetter; //Field offset: 0x80
	public Func<float> incStepMultGetter; //Field offset: 0x88
	public Func<float> decimalsGetter; //Field offset: 0x90

	public DebugUIHandlerIndirectFloatField() { }

	private void ChangeValue(bool fast, float multiplier) { }

	public void Init() { }

	public override void OnDecrement(bool fast) { }

	public override void OnDeselection() { }

	public override void OnIncrement(bool fast) { }

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	private void UpdateValueLabel() { }

}
