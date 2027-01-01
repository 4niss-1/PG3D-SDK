//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Color")]
[ExecuteInEditMode]
public class UIButtonColor : UIWidgetContainer
{
	public enum 丒丙上丌且丄丁一丆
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
	protected Color 丟丆专丌丕且丌丕世; //Field offset: 0x5C
	protected Color 下丄与东丑丌丈丐丘; //Field offset: 0x6C
	protected bool 丂万丄万一丛下丄丒; //Field offset: 0x7C
	protected UIWidget 七世业上丂万丁丆丄; //Field offset: 0x80
	protected 丒丙上丌且丄丁一丆 专上东与丙丙丈下业; //Field offset: 0x88

	public 丒丙上丌且丄丁一丆 下上丞丐专三丁三丕
	{
		 get { } //Length: 7
		 set { } //Length: 23
	}

	public Color 丑丒专专丙专上丙丛
	{
		 get { } //Length: 65
		 set { } //Length: 100
	}

	public virtual bool 丕丏东丈丘丏东丏一
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public UIButtonColor() { }

	public void CacheDefaultColor() { }

	public Color get_defaultColor() { }

	public virtual bool get_isEnabled() { }

	public 丒丙上丌且丄丁一丆 get_state() { }

	[ContextMenu("Log isEnabled")]
	public void LogIsEnabled() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnHover(bool 丏丏东东与三丈丒丏) { }

	protected virtual void OnPress(bool 七丕业不丒丂且丑丘) { }

	public void ResetDefaultColor() { }

	public void set_defaultColor(Color 丁丗世下七丒丑丏丒) { }

	public virtual void set_isEnabled(bool 丁丗世下七丒丑丏丒) { }

	public void set_state(丒丙上丌且丄丁一丆 丁丗世下七丒丑丏丒) { }

	public virtual void SetState(丒丙上丌且丄丁一丆 下上丞丐专三丁三丕, bool 丝七丐丄一丒丐下业) { }

	private void Start() { }

	public void UpdateColor(bool 丝七丐丄一丒丐下业) { }

	protected virtual void 丁丒东丐丞丄丂丗一() { }

	protected virtual void 上丐丁与丗七与与且() { }

	protected virtual void 丞丂丄一丙丘丂丁丐() { }

}
