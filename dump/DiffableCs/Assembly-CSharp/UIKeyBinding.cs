//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Key Binding")]
public class UIKeyBinding : MonoBehaviour
{
	internal enum 丁丄不丝丑下丟丏丝 : int
	{
		PressAndClick = 0,
		Select = 1,
		All = 2,
	}

	internal enum 丙东丘丟丗丟丂丐丌 : int
	{
		Any = 0,
		Shift = 1,
		Control = 2,
		Alt = 3,
		None = 4,
	}

	private static List<UIKeyBinding> 丙丌丈丛丛丑丛丏丐; //Field offset: 0x0
	public KeyCode keyCode; //Field offset: 0x20
	public 丙东丘丟丗丟丂丐丌 modifier; //Field offset: 0x24
	public 丁丄不丝丑下丟丏丝 action; //Field offset: 0x28
	private bool 丁丈丙上丂世丗丂丌; //Field offset: 0x2C
	private bool 业丈一丝丟不丌七不; //Field offset: 0x2D
	private bool 东丒丏丌下丁丗七丆; //Field offset: 0x2E

	private static UIKeyBinding() { }

	public UIKeyBinding() { }

	public static bool IsBound(KeyCode 一且丂业丕万且丆与) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnSubmit() { }

	protected override void Start() { }

	protected override void Update() { }

	protected override void 七丁丁东万丑丂丁业() { }

	protected override void 丐丂丛上丞丟下万丁(bool 东丕与丒丅不丟丈上) { }

	protected override bool 丝丘业丅丗丄丐丙不() { }

}
