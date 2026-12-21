//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Color")]
public class TweenColor : UITweener
{
	public Color from; //Field offset: 0x80
	public Color to; //Field offset: 0x90
	private bool 丆不上丁丅丞丛一一; //Field offset: 0xA0
	private UIWidget 丟专丞丆与丌丄且且; //Field offset: 0xA8
	private Material 丘丌丆丒丛丘一专专; //Field offset: 0xB0
	private Light 业万丞丛下不丞一上; //Field offset: 0xB8
	private SpriteRenderer 丙下世丘丁丏丗世世; //Field offset: 0xC0

	[Obsolete("Use 'value' instead")]
	public Color 丌丆丗丙专丄东与丕
	{
		 get { } //Length: 37
		 set { } //Length: 30
	}

	public Color 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 396
		 set { } //Length: 517
	}

	public TweenColor() { }

	public static TweenColor Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, Color 丌丆丗丙专丄东与丕) { }

	public Color get_color() { }

	public Color get_value() { }

	public void set_color(Color 丒丂丐丘丂三丅丐丕) { }

	public void set_value(Color 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 丂丞丕不七丌丒且专() { }

	private void 万业丛丂丌专三丏丈() { }

	private void 三丒万丂下万不下三() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
