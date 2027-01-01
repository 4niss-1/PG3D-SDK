//Type is in global namespace

public class MultButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, bool> <>9__21_0; //Field offset: 0x8
		public static Func<GameObject, bool> <>9__22_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 下专七丞专下下丄丒(GameObject x) { }

		internal bool 丙丏丒世不丂丆丝丗(GameObject x) { }

	}

	private enum 一丛三丝丂丏丐丐丆
	{
		normal = 0,
		pressed = 1,
		disabled = 2,
	}

	[SerializeField]
	private GameObject[] _objects; //Field offset: 0x20
	private 一丛三丝丂丏丐丐丆 下上丞丐专三丁三丕; //Field offset: 0x28
	[Header("normal")]
	[Header("Colors")]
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

	public string 一丙丈丈丕丁丙不业
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string 丛三与丆不丁与丂丞
	{
		 get { } //Length: 5
		 set { } //Length: 73
	}

	public string 丛与丌丝丞万丕丙三
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public MultButton() { }

	public void AddTargetObject(GameObject 七丙丛丕丘七且丒不) { }

	public string get_disabledSpriteName() { }

	public string get_normalSpriteName() { }

	public string get_pressedSpriteName() { }

	private void OnPress(bool 丅丒上丆丈丂业不丘) { }

	public void set_disabledSpriteName(string 丁丗世下七丒丑丏丒) { }

	public void set_normalSpriteName(string 丁丗世下七丒丑丏丒) { }

	public void set_pressedSpriteName(string 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	private void 丆丙七三丑丞七丐丈(一丛三丝丂丏丐丐丆 下上丞丐专三丁三丕) { }

	private void 下世丞下且上丟上下(Color 世丈与丂丙丟丁丆专) { }

	private void 丐丁丐万丛丌丆丘上(string 丝下丌丒丄丏丄上丗) { }

}
