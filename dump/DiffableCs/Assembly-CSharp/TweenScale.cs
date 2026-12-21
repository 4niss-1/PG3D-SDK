//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Scale")]
public class TweenScale : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	public bool updateTable; //Field offset: 0x98
	private Transform 业专丑万丘丂丑世七; //Field offset: 0xA0
	private UITable 七不丗丄一丕丐丐丅; //Field offset: 0xA8

	[Obsolete("Use 'value' instead")]
	public Vector3 丆丆丄世不丆丘三丂
	{
		 get { } //Length: 71
		 set { } //Length: 65
	}

	public Vector3 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 71
		 set { } //Length: 65
	}

	public Transform 东丙七丁一丟丗世丑
	{
		 get { } //Length: 136
	}

	public TweenScale() { }

	public static TweenScale Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, Vector3 丆丆丄世不丆丘三丂) { }

	public Transform get_cachedTransform() { }

	public Vector3 get_scale() { }

	public Vector3 get_value() { }

	public void set_scale(Vector3 丒丂丐丘丂三丅丐丕) { }

	public void set_value(Vector3 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 万业丛丂丌专三丏丈() { }

	private void 三丒万丂下万不下三() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
