//Type is in global namespace

public class NJGAtlas : MonoBehaviour
{
	public class Sprite
	{
		public int id; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public Rect uvs; //Field offset: 0x20
		public bool initialized; //Field offset: 0x30
		private Vector2 mPos; //Field offset: 0x34
		private Vector2 mSize; //Field offset: 0x3C

		public float height
		{
			 get { } //Length: 69
		}

		public Vector2 position
		{
			 get { } //Length: 204
		}

		public Vector2 size
		{
			 get { } //Length: 257
		}

		public float width
		{
			 get { } //Length: 69
		}

		public Sprite() { }

		public float get_height() { }

		public Vector2 get_position() { }

		public Vector2 get_size() { }

		public float get_width() { }

	}

	public Shader shader; //Field offset: 0x20
	public int size; //Field offset: 0x28
	public int padding; //Field offset: 0x2C
	public Sprite[] sprites; //Field offset: 0x30
	public Texture2D texture; //Field offset: 0x38
	public Material spriteMaterial; //Field offset: 0x40
	private List<string> 丐丁丈丄丏丛丙丂丂; //Field offset: 0x48

	public NJGAtlas() { }

	public void ChangeColor(Mesh 丝七丆丐丘丛丞丒丄, Color 一丁专丄丑专丄七丐) { }

	public void ChangeSprite(Mesh 丝七丆丐丘丛丞丒丄, Rect 东丏丛丒世丒不丄丒) { }

	public void CreateSprite(GameObject 七丙丛丕丘七且丒不, Rect 东丏丛丒世丒不丄丒, Color 一丁专丄丑专丄七丐) { }

	public List<string> GetListOfSprites() { }

	public List<string> GetListOfSprites(string 下一不丏丟丗丈丙丂) { }

	public Sprite GetSprite(int 不丟丏丑丆丄丝丛丑) { }

	public Sprite GetSprite(string 丝下丌丒丄丏丄上丗) { }

}
