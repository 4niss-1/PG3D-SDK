//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Height")]
[RequireComponent(typeof(UIWidget))]
public class TweenHeight : UITweener
{
	public int from; //Field offset: 0x80
	public int to; //Field offset: 0x84
	public bool updateTable; //Field offset: 0x88
	private UIWidget 丟专丞丆与丌丄且且; //Field offset: 0x90
	private UITable 七不丗丄一丕丐丐丅; //Field offset: 0x98

	public int 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 32
		 set { } //Length: 43
	}

	[Obsolete("Use 'value' instead")]
	public int 丗丕丒丏业丐三丗丟
	{
		 get { } //Length: 32
		 set { } //Length: 43
	}

	public UIWidget 丕业丏万业业丆丈丝
	{
		 get { } //Length: 153
	}

	public TweenHeight() { }

	public static TweenHeight Begin(UIWidget 业丑三丂丕丄与下世, float 上丆丈丗且丝丙丞七, int 丗丕丒丏业丐三丗丟) { }

	public UIWidget get_cachedWidget() { }

	public int get_height() { }

	public int get_value() { }

	public void set_height(int 丒丂丐丘丂三丅丐丕) { }

	public void set_value(int 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 万业丛丂丌专三丏丈() { }

	private void 三丒万丂下万不下三() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
