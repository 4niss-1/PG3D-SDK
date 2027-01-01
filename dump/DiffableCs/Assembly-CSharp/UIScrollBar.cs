//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Scroll Bar")]
[ExecuteInEditMode]
public class UIScrollBar : UISlider
{
	private enum 丌丅丒七丏丙丁下丒
	{
		Horizontal = 0,
		Vertical = 1,
		Upgraded = 2,
	}

	[HideInInspector]
	[SerializeField]
	protected float mSize; //Field offset: 0x88
	[HideInInspector]
	[SerializeField]
	private float mScroll; //Field offset: 0x8C
	[HideInInspector]
	[SerializeField]
	private 丌丅丒七丏丙丁下丒 mDir; //Field offset: 0x90

	[Obsolete("Use 'value' instead")]
	public float 丙丁一东东丛一丄且
	{
		 get { } //Length: 70
		 set { } //Length: 8
	}

	public float 丞丆上丈不丄丌与丌
	{
		 get { } //Length: 9
		 set { } //Length: 401
	}

	public UIScrollBar() { }

	public override void ForceUpdate() { }

	public float get_barSize() { }

	public float get_scrollValue() { }

	public void set_barSize(float 丁丗世下七丒丑丏丒) { }

	public void set_scrollValue(float 丁丗世下七丒丑丏丒) { }

	protected override float 丂上万丟与一世且万(Vector2 丟丄丈丑丐丈东丒世) { }

	protected override void 丈下不丁丘丅丁丏丟() { }

	protected override void 丟专丙丅不丝与丗与() { }

}
