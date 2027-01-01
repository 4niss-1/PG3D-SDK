namespace Rilisoft;

public class ToggleGroupHalper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIToggle, bool> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丝丙丌丟三业丝丏丐(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 丂专万且丁七专专与
	{
		public string goName; //Field offset: 0x10

		public 丂专万且丁七专专与() { }

		internal bool 七专业与丘上丂不丅(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 丈下丙丕丆上世丕上
	{
		public string name; //Field offset: 0x10

		public 丈下丙丕丆上世丕上() { }

		internal bool 业丅丂丁上下丅丆丒(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class 丞且上丒丐丒丄丗下
	{
		public string name; //Field offset: 0x10
		public ToggleGroupHalper <>4__this; //Field offset: 0x18

		public 丞且上丒丐丒丄丗下() { }

		internal void 丛七世丌丛专万三丏() { }

	}

	[SerializeField]
	private int _toggleGroup; //Field offset: 0x20
	private Dictionary<UIToggle, EventDelegate> 丗不丑丟七丙上丈丐; //Field offset: 0x28
	[CompilerGenerated]
	private Action<string, bool> 丙丘东下丘不丘万丑; //Field offset: 0x30

	public event Action<string, bool> 丙丘东下丘不丘万丑
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ToggleGroupHalper() { }

	[CompilerGenerated]
	public void add_OnSelectedToggleChanged(Action<string, bool> 丁丗世下七丒丑丏丒) { }

	public UIToggle GetSelectedToggle() { }

	public List<UIToggle> GetToggles() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnSelectedToggleChanged(Action<string, bool> 丁丗世下七丒丑丏丒) { }

	public void SelectToggle(string 丗丒专三丞上丁与与) { }

	[CompilerGenerated]
	private bool 上丝丝世丈七且世且(UIToggle 丕丙下丕丈世丒丒丑) { }

	private void 丑不丆丕世丗业丙东(string 丐丆不丞丕东丂不一) { }

}
