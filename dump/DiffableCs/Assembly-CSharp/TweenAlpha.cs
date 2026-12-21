//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class TweenAlpha : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private bool 丆不上丁丅丞丛一一; //Field offset: 0x88
	private UIRect 不世丐与且丏丄世丘; //Field offset: 0x90
	private Material 丘丌丆丒丛丘一专专; //Field offset: 0x98
	private SpriteRenderer 丙下世丘丁丏丗世世; //Field offset: 0xA0

	[Obsolete("Use 'value' instead")]
	public float 丌丌丏丁一下丕丑业
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public float 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 351
		 set { } //Length: 508
	}

	public TweenAlpha() { }

	public static TweenAlpha Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, float 丌丌丏丁一下丕丑业) { }

	public float get_alpha() { }

	public float get_value() { }

	public void set_alpha(float 丒丂丐丘丂三丅丐丕) { }

	public void set_value(float 丒丂丐丘丂三丅丐丕) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	private void 丂丞丕不七丌丒且专() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
