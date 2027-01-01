//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Slider")]
[ExecuteInEditMode]
public class UISlider : UIProgressBar
{
	private enum 丌丅丒七丏丙丁下丒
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
	private 丌丅丒七丏丙丁下丒 direction; //Field offset: 0x7C
	[HideInInspector]
	[SerializeField]
	protected bool mInverted; //Field offset: 0x80

	public bool 丅丐丟丙丞下七丅丗
	{
		 get { } //Length: 243
	}

	[Obsolete("Use 'value' instead")]
	public float 丅丑业丑丛丁万丛丂
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	[Obsolete("Use 'fillDirection' instead")]
	public bool 且七丛且与丂丂丁不
	{
		 get { } //Length: 7
		 set { } //Length: 3
	}

	public UISlider() { }

	public bool get_inverted() { }

	public bool get_isColliderEnabled() { }

	public float get_sliderValue() { }

	private void OnDisable() { }

	public override void OnPan(Vector2 丝丛丑七丝丁丌三世) { }

	public void set_inverted(bool 丁丗世下七丒丑丏丒) { }

	public void set_sliderValue(float 丁丗世下七丒丑丏丒) { }

	[Obsolete]
	protected void 丂丞丟丏世不万丈专(GameObject 七丙丛丕丘七且丒不, Vector2 丝丛丑七丝丁丌三世) { }

	protected void 丅丆三丂东丟丑丕业(GameObject 七丙丛丕丘七且丒不, Vector2 丝丛丑七丝丁丌三世) { }

	protected override void 丈下不丁丘丅丁丏丟() { }

	protected void 上丂丏与丅且且丐七(GameObject 七丙丛丕丘七且丒不, bool 七丕业不丒丂且丑丘) { }

	protected void 与丛世丈东业丝一丒(GameObject 七丙丛丕丘七且丒不, Vector2 丝丛丑七丝丁丌三世) { }

	[Obsolete]
	protected void 且丄丒丂世上丆七丟(GameObject 七丙丛丕丘七且丒不, Vector2 丝丛丑七丝丁丌三世) { }

	protected void 丕专丆三且丗丑丘丄(GameObject 七丙丛丕丘七且丒不, bool 七丕业不丒丂且丑丘) { }

	protected override void 丟专丙丅不丝与丗与() { }

}
