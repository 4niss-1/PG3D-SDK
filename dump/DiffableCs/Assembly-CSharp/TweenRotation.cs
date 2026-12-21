//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class TweenRotation : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	public bool quaternionLerp; //Field offset: 0x98
	private Transform 业专丑万丘丂丑世七; //Field offset: 0xA0

	public Quaternion 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 63
		 set { } //Length: 56
	}

	[Obsolete("Use 'value' instead")]
	public Quaternion 专丐丆七丘丗丘丅丛
	{
		 get { } //Length: 63
		 set { } //Length: 56
	}

	public Transform 东丙七丁一丟丗世丑
	{
		 get { } //Length: 136
	}

	public TweenRotation() { }

	public static TweenRotation Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, Quaternion 丗丈东丟七三丞丟且) { }

	public Transform get_cachedTransform() { }

	public Quaternion get_rotation() { }

	public Quaternion get_value() { }

	public void set_rotation(Quaternion 丒丂丐丘丂三丅丐丕) { }

	public void set_value(Quaternion 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 万业丛丂丌专三丏丈() { }

	private void 三丒万丂下万不下三() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
