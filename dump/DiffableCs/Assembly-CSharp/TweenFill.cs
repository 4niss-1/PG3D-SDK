//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Fill")]
public class TweenFill : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private bool 丆不上丁丅丞丛一一; //Field offset: 0x88
	private UIBasicSprite 丗丗丄丈丝丄与专且; //Field offset: 0x90

	public float 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 160
		 set { } //Length: 157
	}

	public TweenFill() { }

	public static TweenFill Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, float 丅丞丅东丂且丑丂丘) { }

	public float get_value() { }

	public void set_value(float 丒丂丐丘丂三丅丐丕) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	private void 丂丞丕不七丌丒且专() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
