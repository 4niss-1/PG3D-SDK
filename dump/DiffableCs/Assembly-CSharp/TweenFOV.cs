//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Field of View")]
[RequireComponent(typeof(Camera))]
public class TweenFOV : UITweener
{
	public float from; //Field offset: 0x80
	public float to; //Field offset: 0x84
	private Camera 丅业丂不丄丌丐丞三; //Field offset: 0x88

	[Obsolete("Use 'value' instead")]
	public float 丐丕专丘世万丟丐世
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public float 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public Camera 丘且丂万上丞丂丕丟
	{
		 get { } //Length: 153
	}

	public TweenFOV() { }

	public static TweenFOV Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, float 丟丛上丗三丒丗丘丁) { }

	public Camera get_cachedCamera() { }

	public float get_fov() { }

	public float get_value() { }

	public void set_fov(float 丒丂丐丘丂三丅丐丕) { }

	public void set_value(float 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 万业丛丂丌专三丏丈() { }

	private void 三丒万丂下万不下三() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
