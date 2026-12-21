//Type is in global namespace

public class NJGAtlas : MonoBehaviour
{
	internal class Sprite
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
	private List<String> 上三世丐业东丕下丄; //Field offset: 0x48

	public NJGAtlas() { }

	public void ChangeColor(Mesh 上丄业丒丝丏丕丗上, Color 丌丆丗丙专丄东与丕) { }

	public void ChangeSprite(Mesh 上丄业丒丝丏丕丗上, Rect 丟丏丌与丄丟丘丂世) { }

	public void CreateSprite(GameObject 东丂东下丂与下丂与, Rect 丟丏丌与丄丟丘丂世, Color 丌丆丗丙专丄东与丕) { }

	public List<String> GetListOfSprites() { }

	public List<String> GetListOfSprites(string 不丒上七世丆专丁丒) { }

	public Sprite GetSprite(int 丅丐丝与一丌丛丑丒) { }

	public Sprite GetSprite(string 且七七丏丐丘丂与丕) { }

}
