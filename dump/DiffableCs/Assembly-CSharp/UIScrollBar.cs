//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Scroll Bar")]
[ExecuteInEditMode]
public class UIScrollBar : UISlider
{
	private enum 东丂丁丏专且上丙与 : int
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
	private 东丂丁丏专且上丙与 mDir; //Field offset: 0x90

	public float 丁丗丑七下丆丌丙万
	{
		 get { } //Length: 9
		 set { } //Length: 401
	}

	[Obsolete("Use 'value' instead")]
	public float 且上丁丄不专丞丘丅
	{
		 get { } //Length: 70
		 set { } //Length: 8
	}

	public UIScrollBar() { }

	public virtual void ForceUpdate() { }

	public float get_barSize() { }

	public float get_scrollValue() { }

	public void set_barSize(float 丒丂丐丘丂三丅丐丕) { }

	public void set_scrollValue(float 丒丂丐丘丂三丅丐丕) { }

	protected virtual float 丅下丕丟丏丌下丂丌(Vector2 丞丟一丞丘与丒丐丙) { }

	protected virtual void 东专丏且万丛丄丘丌() { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

}
