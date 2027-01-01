//Type is in global namespace

public class TouchButton : MonoBehaviour
{
	[HideInInspector]
	public Rect zoneRect; //Field offset: 0x20
	protected bool 丕丏东丈丘丏东丏一; //Field offset: 0x30
	protected bool 丛丗丑丌丛业丌丌与; //Field offset: 0x31
	protected bool 丁丗与丏丞世与丘一; //Field offset: 0x32
	protected TouchPadController 世一不与东丌不丂丛; //Field offset: 0x38
	public Action<bool> onPressed; //Field offset: 0x40
	public Action onClick; //Field offset: 0x48
	protected StateHolder 丟业丗丈丒业一丙丞; //Field offset: 0x50
	protected float 万丗专丄丝一东丘丕; //Field offset: 0x58
	protected UISprite 丒丟丞万丁业万丞七; //Field offset: 0x60
	protected bool 丒丙丟丏与万丂丒一; //Field offset: 0x68
	protected bool 丛东世丟丟丞东上丆; //Field offset: 0x69
	private bool 丏丑丄丄丕丘丂丗丝; //Field offset: 0x6A
	private Transform 不上丅丛丒东丙丘万; //Field offset: 0x70
	private Vector3 丌万丄丙世丟丈丆与; //Field offset: 0x78

	public bool 七丕业不丒丂且丑丘
	{
		 get { } //Length: 5
	}

	internal Transform 丄丕丈丂丅丟丄丈七
	{
		 get { } //Length: 138
	}

	public TouchButton() { }

	private void Awake() { }

	public virtual void ButtonUpdate() { }

	public void CalculateButtonRect(Camera 专丝丁且丄丑不且丕) { }

	public virtual bool CanPress() { }

	public bool get_isPressed() { }

	public virtual bool IsActive() { }

	public virtual bool IsVisualBlock() { }

	private void LateUpdate() { }

	public virtual void OnClick() { }

	protected virtual void OnEnable() { }

	public virtual bool OnPress(bool 丈丗丆丈上丆丕丅且, Vector3 丘丘丒下且七下丄丁) { }

	public virtual void OnPressed(bool 丏丅丂世下丅丑东丝) { }

	public virtual void Reset() { }

	public void SetButtonSize(int 一业七丛东丑东丕世) { }

	public virtual void SetEnabled(bool 业专丅专丂丙丘丁丐) { }

	public virtual void SetGreenBlink(bool 业专丅专丂丙丘丁丐) { }

	public virtual void SetPressed(bool 丏丅丂世下丅丑东丝) { }

	public virtual void SetRedBlink(bool 业专丅专丂丙丘丁丐) { }

	private void Update() { }

	internal void 丈上丝专丞丄丑不丙(丄丘丕与丘东且丑与 丘丙专东东丒与丕丘) { }

	internal void 丈上丝专丞丄丑不丙(丕丕丏丘丏丏业且丟 上专丟丐丑丆七丐丗) { }

	internal void 丈与丏不丒上上丈万(float 丕丘三丌七丒丄三丌) { }

	internal void 世丈世下丕世三丂三(丕丕丏丘丏丏业且丟 上专丟丐丑丆七丐丗, Transform 丕世丘上与丌丂丝丗) { }

	internal Transform 丛丞世丅丁丙丅与专() { }

}
