//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Key Binding")]
public class UIKeyBinding : MonoBehaviour
{
	public enum 丆一丘丂丐丙丕丗专
	{
		PressAndClick = 0,
		Select = 1,
		All = 2,
	}

	public enum 丛丌丝丙丑丞且丟丗
	{
		Any = 0,
		Shift = 1,
		Control = 2,
		Alt = 3,
		None = 4,
	}

	private static List<UIKeyBinding> 丟东丘上与与世业世; //Field offset: 0x0
	public KeyCode keyCode; //Field offset: 0x20
	public 丛丌丝丙丑丞且丟丗 modifier; //Field offset: 0x24
	public 丆一丘丂丐丙丕丗专 action; //Field offset: 0x28
	private bool 丆丘丝三丈七万丑东; //Field offset: 0x2C
	private bool 丂丂丒丂丟一东丌世; //Field offset: 0x2D
	private bool 丞丆与业世丅丗业上; //Field offset: 0x2E

	private static UIKeyBinding() { }

	public UIKeyBinding() { }

	public static bool IsBound(KeyCode 丈丟丐与三丕丈万七) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnSubmit() { }

	protected virtual void Start() { }

	protected virtual void Update() { }

	protected virtual void 丆丂丒丆下丅万丒丛(bool 丅丒上丆丈丂业不丘) { }

	protected virtual void 不下丈万不下丂丁丄() { }

	protected virtual bool 丕丙丒丟七业专丛丗() { }

}
