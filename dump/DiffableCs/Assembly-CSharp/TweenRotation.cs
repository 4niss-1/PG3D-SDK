//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class TweenRotation : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	public bool quaternionLerp; //Field offset: 0x98
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0xA0

	public Quaternion 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 63
		 set { } //Length: 56
	}

	[Obsolete("Use 'value' instead")]
	public Quaternion 万世丅东业且丅下丅
	{
		 get { } //Length: 63
		 set { } //Length: 56
	}

	public Transform 与上丏与下丛不东下
	{
		 get { } //Length: 136
	}

	public TweenRotation() { }

	public static TweenRotation Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐, Quaternion 不专且丕三丏丏丟专) { }

	public Transform get_cachedTransform() { }

	public Quaternion get_rotation() { }

	public Quaternion get_value() { }

	public void set_rotation(Quaternion 丁丗世下七丒丑丏丒) { }

	public void set_value(Quaternion 丁丗世下七丒丑丏丒) { }

	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue() { }

	protected override void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

	private void 丄业业丌下丆丐上七() { }

	private void 丅与丕丅与丛丞丙一() { }

}
