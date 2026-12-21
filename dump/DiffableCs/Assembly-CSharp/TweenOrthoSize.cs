//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
{
	public float from; //Field offset: 0x80
	public float to; //Field offset: 0x84
	private Camera 丅业丂不丄丌丐丞三; //Field offset: 0x88

	public float 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	[Obsolete("Use 'value' instead")]
	public float 丗丞世万且丞东丑下
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public Camera 丘且丂万上丞丂丕丟
	{
		 get { } //Length: 153
	}

	public TweenOrthoSize() { }

	public static TweenOrthoSize Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, float 丟丛上丗三丒丗丘丁) { }

	public Camera get_cachedCamera() { }

	public float get_orthoSize() { }

	public float get_value() { }

	public void set_orthoSize(float 丒丂丐丘丂三丅丐丕) { }

	public void set_value(float 丒丂丐丘丂三丅丐丕) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
