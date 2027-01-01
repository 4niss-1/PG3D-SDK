//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class TweenAlpha : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private bool 东业丈丗丙丂丄丌丐; //Field offset: 0x88
	private UIRect 业丁丄丁丏丗丅丐三; //Field offset: 0x90
	private Material 东丕丈且与丈万丟丏; //Field offset: 0x98
	private SpriteRenderer 业东下丁丏与丝丟东; //Field offset: 0xA0

	[Obsolete("Use 'value' instead")]
	public float 丁上丈丛丌丄专丏丆
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public float 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 351
		 set { } //Length: 508
	}

	public TweenAlpha() { }

	public static TweenAlpha Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐, float 丁上丈丛丌丄专丏丆) { }

	public float get_alpha() { }

	public float get_value() { }

	public void set_alpha(float 丁丗世下七丒丑丏丒) { }

	public void set_value(float 丁丗世下七丒丑丏丒) { }

	public override void SetEndToCurrentValue() { }

	public override void SetStartToCurrentValue() { }

	protected override void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

	private void 丈丞丕与丆丈丝下万() { }

}
