//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Width")]
[RequireComponent(typeof(UIWidget))]
public class TweenWidth : UITweener
{
	public int from; //Field offset: 0x80
	public int to; //Field offset: 0x84
	public bool updateTable; //Field offset: 0x88
	private UIWidget 七世业上丂万丁丆丄; //Field offset: 0x90
	private UITable 丄丙丂丈丙丞丙丟丌; //Field offset: 0x98

	public int 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 32
		 set { } //Length: 43
	}

	public UIWidget 三丘丏丑丁丟与丂上
	{
		 get { } //Length: 153
	}

	[Obsolete("Use 'value' instead")]
	public int 丟专七且丂丛丞专丌
	{
		 get { } //Length: 32
		 set { } //Length: 43
	}

	public TweenWidth() { }

	public static TweenWidth Begin(UIWidget 丐丑不丛丑丗丙丄不, float 不丅七丞与丕丘丙丐, int 丟专七且丂丛丞专丌) { }

	public UIWidget get_cachedWidget() { }

	public int get_value() { }

	public int get_width() { }

	public void set_value(int 丁丗世下七丒丑丏丒) { }

	public void set_width(int 丁丗世下七丒丑丏丒) { }

	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue() { }

	protected override void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

	private void 丄业业丌下丆丐上七() { }

	private void 丅与丕丅与丛丞丙一() { }

}
