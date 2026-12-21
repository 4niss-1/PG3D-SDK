namespace Rilisoft;

public class ToggleGroupHalper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIToggle, Boolean> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 上上丛丞丆与七不丑(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 丅丗七丁丏三丂丏丕
	{
		public string name; //Field offset: 0x10
		public ToggleGroupHalper <>4__this; //Field offset: 0x18

		public 丅丗七丁丏三丂丏丕() { }

		internal void 上丆万丕丄不三丕三() { }

	}

	[CompilerGenerated]
	private sealed class 丅丗丙丗专丘三下丕
	{
		public string goName; //Field offset: 0x10

		public 丅丗丙丗专丘三下丕() { }

		internal bool 且丙丌丘与丞丐东丟(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 上东下七上丛丏一东
	{
		public string name; //Field offset: 0x10

		public 上东下七上丛丏一东() { }

		internal bool 下丁下丏且七丝丟七(UIToggle t) { }

	}

	[SerializeField]
	private int _toggleGroup; //Field offset: 0x20
	private Dictionary<UIToggle, EventDelegate> 世东业三世丝世专丂; //Field offset: 0x28
	[CompilerGenerated]
	private Action<String, Boolean> 下专与丗丌丒三丞丙; //Field offset: 0x30

	public event Action<String, Boolean> 下专与丗丌丒三丞丙
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ToggleGroupHalper() { }

	[CompilerGenerated]
	public void add_OnSelectedToggleChanged(Action<String, Boolean> 丒丂丐丘丂三丅丐丕) { }

	public UIToggle GetSelectedToggle() { }

	public List<UIToggle> GetToggles() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnSelectedToggleChanged(Action<String, Boolean> 丒丂丐丘丂三丅丐丕) { }

	public void SelectToggle(string 不丑丈下丐丈丈丟丒) { }

	[CompilerGenerated]
	private bool 丙丐丄丏丁七丐七三(UIToggle 东世丂丗丄丏丁不丝) { }

	private void 东丐且丐丐丘丑下丏(string 丆万丘丑七专丆七且) { }

}
