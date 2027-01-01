//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenPosition : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	[HideInInspector]
	public bool worldSpace; //Field offset: 0x98
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0xA0
	private UIRect 业丁丄丁丏丗丅丐三; //Field offset: 0xA8

	public Vector3 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 110
		 set { } //Length: 408
	}

	public Transform 与上丏与下丛不东下
	{
		 get { } //Length: 136
	}

	[Obsolete("Use 'value' instead")]
	public Vector3 丘丘丒下且七下丄丁
	{
		 get { } //Length: 110
		 set { } //Length: 39
	}

	public TweenPosition() { }

	private void Awake() { }

	public static TweenPosition Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐, Vector3 一一丛与丝丝丅丞丏) { }

	public static TweenPosition Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐, Vector3 一一丛与丝丝丅丞丏, bool 专丂丄丙丂东丄万丅) { }

	public Transform get_cachedTransform() { }

	public Vector3 get_position() { }

	public Vector3 get_value() { }

	public void set_position(Vector3 丁丗世下七丒丑丏丒) { }

	public void set_value(Vector3 丁丗世下七丒丑丏丒) { }

	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue() { }

	protected override void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

	private void 丄业业丌下丆丐上七() { }

	private void 丅与丕丅与丛丞丙一() { }

}
