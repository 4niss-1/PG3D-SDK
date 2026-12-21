//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenPosition : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	[HideInInspector]
	public bool worldSpace; //Field offset: 0x98
	private Transform 业专丑万丘丂丑世七; //Field offset: 0xA0
	private UIRect 不世丐与且丏丄世丘; //Field offset: 0xA8

	[Obsolete("Use 'value' instead")]
	public Vector3 七万丁丞丒丒丘丛万
	{
		 get { } //Length: 110
		 set { } //Length: 39
	}

	public Vector3 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 110
		 set { } //Length: 408
	}

	public Transform 东丙七丁一丟丗世丑
	{
		 get { } //Length: 136
	}

	public TweenPosition() { }

	private void Awake() { }

	public static TweenPosition Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, Vector3 丈万一丗丕专丌丌丑) { }

	public static TweenPosition Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, Vector3 丈万一丗丕专丌丌丑, bool 且丒与丏且业丘万丒) { }

	public Transform get_cachedTransform() { }

	public Vector3 get_position() { }

	public Vector3 get_value() { }

	public void set_position(Vector3 丒丂丐丘丂三丅丐丕) { }

	public void set_value(Vector3 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 万业丛丂丌专三丏丈() { }

	private void 三丒万丂下万不下三() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
