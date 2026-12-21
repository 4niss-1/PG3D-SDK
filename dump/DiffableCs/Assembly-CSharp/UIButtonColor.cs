//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Color")]
[ExecuteInEditMode]
public class UIButtonColor : UIWidgetContainer
{
	internal enum 丝世丁丌丘下丙丁丈 : int
	{
		Normal = 0,
		Hover = 1,
		Pressed = 2,
		Disabled = 3,
	}

	public GameObject tweenTarget; //Field offset: 0x20
	public Color hover; //Field offset: 0x28
	public Color pressed; //Field offset: 0x38
	public Color disabledColor; //Field offset: 0x48
	public float duration; //Field offset: 0x58
	protected Color 丐业七业丕三丙万丟; //Field offset: 0x5C
	protected Color 与丙丞丄一东且丙丟; //Field offset: 0x6C
	protected bool 丟世丆丄丝丘不东丑; //Field offset: 0x7C
	protected UIWidget 丟专丞丆与丌丄且且; //Field offset: 0x80
	protected 丝世丁丌丘下丙丁丈 丙与与丈东丟丁丈上; //Field offset: 0x88

	public override bool 三且丘丆七东一丞一
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public 丝世丁丌丘下丙丁丈 且专丆丑与丂丟不与
	{
		 get { } //Length: 7
		 set { } //Length: 23
	}

	public Color 世且丒丑不丐丕且与
	{
		 get { } //Length: 65
		 set { } //Length: 100
	}

	public UIButtonColor() { }

	public void CacheDefaultColor() { }

	public Color get_defaultColor() { }

	public override bool get_isEnabled() { }

	public 丝世丁丌丘下丙丁丈 get_state() { }

	[ContextMenu("Log isEnabled")]
	public void LogIsEnabled() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnHover(bool 丙上下丏且上万丗上) { }

	protected override void OnPress(bool 丘丟七丘一一丏丝业) { }

	public void ResetDefaultColor() { }

	public void set_defaultColor(Color 丒丂丐丘丂三丅丐丕) { }

	public override void set_isEnabled(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_state(丝世丁丌丘下丙丁丈 丒丂丐丘丂三丅丐丕) { }

	public override void SetState(丝世丁丌丘下丙丁丈 且专丆丑与丂丟不与, bool 丈丏一丒丑丈丄东丗) { }

	private void Start() { }

	public void UpdateColor(bool 丈丏一丒丑丈丄东丗) { }

	protected override void 三与专不不一丆丒上() { }

	protected override void 丌世一丞丅丞丗专世() { }

	protected override void 东丙专丕业丆丟丑万() { }

}
