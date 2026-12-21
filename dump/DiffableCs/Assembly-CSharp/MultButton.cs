//Type is in global namespace

public class MultButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__21_0; //Field offset: 0x8
		public static Func<GameObject, Boolean> <>9__22_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丅丝丕丄丙丏丘专七(GameObject x) { }

		internal bool 丈丞丝丅世丕丕一丑(GameObject x) { }

	}

	private enum 丂东丛丐万丕业丟丟 : int
	{
		normal = 0,
		pressed = 1,
		disabled = 2,
	}

	[SerializeField]
	private GameObject[] _objects; //Field offset: 0x20
	private 丂东丛丐万丕业丟丟 且专丆丑与丂丟不与; //Field offset: 0x28
	[Header("Colors")]
	[Header("normal")]
	public Color normal; //Field offset: 0x2C
	[Header("pressed")]
	public Color pressed; //Field offset: 0x3C
	[Header("disabled")]
	public Color disabled; //Field offset: 0x4C
	[SerializeField]
	private string _normalSpriteName; //Field offset: 0x60
	[SerializeField]
	private string _pressedSpriteName; //Field offset: 0x68
	[SerializeField]
	private string _disabledSpriteName; //Field offset: 0x70

	public string 七丙不且万丄丑世丗
	{
		 get { } //Length: 5
		 set { } //Length: 73
	}

	public string 丘丝丒丞与丅丐万且
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string 丞专下世丌丙丕三七
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public MultButton() { }

	public void AddTargetObject(GameObject 东丂东下丂与下丂与) { }

	public string get_disabledSpriteName() { }

	public string get_normalSpriteName() { }

	public string get_pressedSpriteName() { }

	private void OnPress(bool 东丕与丒丅不丟丈上) { }

	public void set_disabledSpriteName(string 丒丂丐丘丂三丅丐丕) { }

	public void set_normalSpriteName(string 丒丂丐丘丂三丅丐丕) { }

	public void set_pressedSpriteName(string 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	private void 不业东三丑世丅丘丅(Color 专世丅世且三东丟丏) { }

	private void 丘丘丑丐丗丏丆丁丗(丂东丛丐万丕业丟丟 且专丆丑与丂丟不与) { }

	private void 丟丗万丛丙下东七丁(string 且七七丏丐丘丂与丕) { }

}
