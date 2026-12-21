//Type is in global namespace

public class StateHolder : MonoBehaviour
{
	internal class ControlGUIState
	{
		public string name; //Field offset: 0x10
		public 丏三丛七三与东不丕 state; //Field offset: 0x18
		public UIBasicSprite[] sprites; //Field offset: 0x20
		public Color[] colors; //Field offset: 0x28
		public GameObject[] go; //Field offset: 0x30
		public Boolean[] active; //Field offset: 0x38
		public GameObject masked; //Field offset: 0x40
		public int maskedIdx; //Field offset: 0x48

		public ControlGUIState() { }

	}

	internal enum 丏三丛七三与东不丕 : int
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
	private 丏三丛七三与东不丕 丑专丄丏丆丞三丄且; //Field offset: 0x30
	public 丏三丛七三与东不丕 currentState; //Field offset: 0x34

	public 丏三丛七三与东不丕 且专丆丑与丂丟不与
	{
		 get { } //Length: 4
		 set { } //Length: 134
	}

	public StateHolder() { }

	public 丏三丛七三与东不丕 get_state() { }

	public void set_state(丏三丛七三与东不丕 丒丂丐丘丂三丅丐丕) { }

	private void 万下丈丈丈丕丒七与(ControlGUIState 且专丆丑与丂丟不与) { }

}
