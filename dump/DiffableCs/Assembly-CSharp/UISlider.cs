//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Slider")]
[ExecuteInEditMode]
public class UISlider : UIProgressBar
{
	private enum 东丂丁丏专且上丙与 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Upgraded = 2,
	}

	[HideInInspector]
	[SerializeField]
	private Transform foreground; //Field offset: 0x70
	[HideInInspector]
	[SerializeField]
	private float rawValue; //Field offset: 0x78
	[HideInInspector]
	[SerializeField]
	private 东丂丁丏专且上丙与 direction; //Field offset: 0x7C
	[HideInInspector]
	[SerializeField]
	protected bool mInverted; //Field offset: 0x80

	[Obsolete("Use 'value' instead")]
	public float 七七一丕丛丙东七丟
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	[Obsolete("Use 'fillDirection' instead")]
	public bool 与丏丅丗七丑丆丅丐
	{
		 get { } //Length: 7
		 set { } //Length: 3
	}

	public bool 丗丙丒不丄丐丁丙下
	{
		 get { } //Length: 243
	}

	public UISlider() { }

	public bool get_inverted() { }

	public bool get_isColliderEnabled() { }

	public float get_sliderValue() { }

	private void OnDisable() { }

	public virtual void OnPan(Vector2 世丙丅丙业丛七丆上) { }

	public void set_inverted(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_sliderValue(float 丒丂丐丘丂三丅丐丕) { }

	[Obsolete]
	protected void 丏一下世一丏丏丑不(GameObject 东丂东下丂与下丂与, Vector2 世丙丅丙业丛七丆上) { }

	protected void 丏丘万丞丌三丒丟丟(GameObject 东丂东下丂与下丂与, Vector2 世丙丅丙业丛七丆上) { }

	protected void 丏丙不丁业丞下东万(GameObject 东丂东下丂与下丂与, Vector2 世丙丅丙业丛七丆上) { }

	protected void 丒丂丘业上丌丟业丐(GameObject 东丂东下丂与下丂与, bool 丘丟七丘一一丏丝业) { }

	protected virtual void 东专丏且万丛丄丘丌() { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

	protected void 丝丂万世丈一丞丈东(GameObject 东丂东下丂与下丂与, bool 丘丟七丘一一丏丝业) { }

	[Obsolete]
	protected void 丟丈丗丌丁万丁丗丄(GameObject 东丂东下丂与下丂与, Vector2 世丙丅丙业丛七丆上) { }

}
