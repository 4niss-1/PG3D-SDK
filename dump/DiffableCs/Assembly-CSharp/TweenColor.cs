//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Color")]
public class TweenColor : UITweener
{
	public Color from; //Field offset: 0x80
	public Color to; //Field offset: 0x90
	private bool 东业丈丗丙丂丄丌丐; //Field offset: 0xA0
	private UIWidget 七世业上丂万丁丆丄; //Field offset: 0xA8
	private Material 东丕丈且与丈万丟丏; //Field offset: 0xB0
	private Light 下世丕不丅丕一且七; //Field offset: 0xB8
	private SpriteRenderer 业东下丁丏与丝丟东; //Field offset: 0xC0

	[Obsolete("Use 'value' instead")]
	public Color 一丁专丄丑专丄七丐
	{
		 get { } //Length: 37
		 set { } //Length: 30
	}

	public Color 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 396
		 set { } //Length: 517
	}

	public TweenColor() { }

	public static TweenColor Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐, Color 一丁专丄丑专丄七丐) { }

	public Color get_color() { }

	public Color get_value() { }

	public void set_color(Color 丁丗世下七丒丑丏丒) { }

	public void set_value(Color 丁丗世下七丒丑丏丒) { }

	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue() { }

	protected override void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

	private void 丄业业丌下丆丐上七() { }

	private void 丅与丕丅与丛丞丙一() { }

	private void 丈丞丕与丆丈丝下万() { }

}
