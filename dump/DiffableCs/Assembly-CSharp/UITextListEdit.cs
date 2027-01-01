//Type is in global namespace

[AddComponentMenu("NGUI/UI/Text List")]
public class UITextListEdit : MonoBehaviour
{
	public enum 丂丂丝丈丙东丆丛丘
	{
		Text = 0,
		Chat = 1,
	}

	protected class 丂丏下东丘丘丑丆丐
	{
		public string[] 世丈丟丝丂万丝丗丟; //Field offset: 0x10
		public string 丄七丏丝万万丈三且; //Field offset: 0x18

		public 丂丏下东丘丘丑丆丐() { }

	}

	public int maxEntries; //Field offset: 0x20
	public float maxHeight; //Field offset: 0x24
	public float maxWidth; //Field offset: 0x28
	protected List<丂丏下东丘丘丑丆丐> 业丙丌丕丂东丅一七; //Field offset: 0x30
	protected float 不东世丂且上一世丗; //Field offset: 0x38
	protected bool 专丄一丘与丆丒丏万; //Field offset: 0x3C
	protected char[] 丘丕万下丟丏七丐丑; //Field offset: 0x40
	protected int 丆丝三丞丑丕丄专丐; //Field offset: 0x48
	public 丂丂丝丈丙东丆丛丘 style; //Field offset: 0x4C
	public bool supportScrollWheel; //Field offset: 0x50
	public UILabel textLabel; //Field offset: 0x58

	public UITextListEdit() { }

	public void Add(string 丄七丏丝万万丈三且) { }

	private void Awake() { }

	public void Clear() { }

	public void OnScroll(float 丝丁万丒七丄丈七丙) { }

	public void OnSelect(bool 丅万丈万丑丝丄丛丞) { }

	protected void 一丘丘丝丛丌七世一(string 丄七丏丝万万丈三且, bool 丂丑丞丄七三业丁业) { }

	protected void 丕丄丙丘丕丒丝世丙() { }

}
