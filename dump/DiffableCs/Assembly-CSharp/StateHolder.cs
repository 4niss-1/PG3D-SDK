//Type is in global namespace

public class StateHolder : MonoBehaviour
{
	public class ControlGUIState
	{
		public string name; //Field offset: 0x10
		public 丗丟下丆丙世丘不专 state; //Field offset: 0x18
		public UIBasicSprite[] sprites; //Field offset: 0x20
		public Color[] colors; //Field offset: 0x28
		public GameObject[] go; //Field offset: 0x30
		public bool[] active; //Field offset: 0x38
		public GameObject masked; //Field offset: 0x40
		public int maskedIdx; //Field offset: 0x48

		public ControlGUIState() { }

	}

	public enum 丗丟下丆丙世丘不专
	{
		active = 0,
		pressed = 1,
		blocked = 2,
		red = 3,
		green = 4,
		yellow = 5,
	}

	public ControlGUIState[] states; //Field offset: 0x20
	public Action<ControlGUIState> OnStateSet; //Field offset: 0x28
	private 丗丟下丆丙世丘不专 不丟丅七丄丈三丞上; //Field offset: 0x30
	public 丗丟下丆丙世丘不专 currentState; //Field offset: 0x34

	public 丗丟下丆丙世丘不专 下上丞丐专三丁三丕
	{
		 get { } //Length: 4
		 set { } //Length: 134
	}

	public StateHolder() { }

	public 丗丟下丆丙世丘不专 get_state() { }

	public void set_state(丗丟下丆丙世丘不专 丁丗世下七丒丑丏丒) { }

	private void 专上丌丕与七东丞七(ControlGUIState 下上丞丐专三丁三丕) { }

}
