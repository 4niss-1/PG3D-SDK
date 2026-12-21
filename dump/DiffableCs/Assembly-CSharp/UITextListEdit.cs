//Type is in global namespace

[AddComponentMenu("NGUI/UI/Text List")]
public class UITextListEdit : MonoBehaviour
{
	internal class 丁丌丝丂上丕丗万下
	{
		public String[] 上不丏业不万一丄上; //Field offset: 0x10
		public string 丁业丞万丌丄丘丕上; //Field offset: 0x18

		public 丁丌丝丂上丕丗万下() { }

	}

	internal enum 丙东一七丐丘与东专 : int
	{
		Text = 0,
		Chat = 1,
	}

	public int maxEntries; //Field offset: 0x20
	public float maxHeight; //Field offset: 0x24
	public float maxWidth; //Field offset: 0x28
	protected List<丁丌丝丂上丕丗万下> 万丌丗与专三丙丑丘; //Field offset: 0x30
	protected float 丅丌丄不丑丆专七丘; //Field offset: 0x38
	protected bool 丈丟专一丁丏丁丂丂; //Field offset: 0x3C
	protected Char[] 一丐丐不丝丈三丐丕; //Field offset: 0x40
	protected int 丑丐丟丝丅丌东专丆; //Field offset: 0x48
	public 丙东一七丐丘与东专 style; //Field offset: 0x4C
	public bool supportScrollWheel; //Field offset: 0x50
	public UILabel textLabel; //Field offset: 0x58

	public UITextListEdit() { }

	public void Add(string 丁业丞万丌丄丘丕上) { }

	private void Awake() { }

	public void Clear() { }

	public void OnScroll(float 东万丝丗东丏七丅丆) { }

	public void OnSelect(bool 丝下丟专且业丆丌丕) { }

	protected void 三丑丗且三丄丙丌丞() { }

	protected void 丟上一丗下丐业下丑(string 丁业丞万丌丄丘丕上, bool 丟上丆且万业不丁丐) { }

}
