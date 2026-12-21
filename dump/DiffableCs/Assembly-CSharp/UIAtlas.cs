//Type is in global namespace

[AddComponentMenu("NGUI/UI/Atlas")]
public class UIAtlas : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<UISpriteData> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 一丄丞与丛丈丅上丈(UISpriteData s1, UISpriteData s2) { }

	}

	private class Sprite
	{
		public string name; //Field offset: 0x10
		public Rect outer; //Field offset: 0x18
		public Rect inner; //Field offset: 0x28
		public bool rotated; //Field offset: 0x38
		public float paddingLeft; //Field offset: 0x3C
		public float paddingRight; //Field offset: 0x40
		public float paddingTop; //Field offset: 0x44
		public float paddingBottom; //Field offset: 0x48

		public bool hasPadding
		{
			 get { } //Length: 57
		}

		public Sprite() { }

		public bool get_hasPadding() { }

	}

	private enum 丞丕丁三丈丌丂与丕 : int
	{
		Pixels = 0,
		TexCoords = 1,
	}

	[HideInInspector]
	[SerializeField]
	private Material material; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private List<UISpriteData> mSprites; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private float mPixelSize; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private UIAtlas mReplacement; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private 丞丕丁三丈丌丂与丕 mCoordinates; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<Sprite> sprites; //Field offset: 0x48
	private int 万丘丕不且东丕丅丈; //Field offset: 0x50
	private Dictionary<String, Int32> 业丟丌丒业一丛丘且; //Field offset: 0x58

	public float 丆丟丏丑丅丈丏丏丑
	{
		 get { } //Length: 130
		 set { } //Length: 182
	}

	public Texture 三不世丛丟丄丘专丙
	{
		 get { } //Length: 195
	}

	public List<UISpriteData> 丌专丙万世不丘丌丒
	{
		 get { } //Length: 166
		 set { } //Length: 141
	}

	public UIAtlas 专丗丒三丟丏丐三七
	{
		 get { } //Length: 5
		 set { } //Length: 398
	}

	public bool 丗三丙上丟万丝万丝
	{
		 get { } //Length: 347
	}

	public Material 丛丒丛东丙丐丙三业
	{
		 get { } //Length: 129
		 set { } //Length: 262
	}

	public UIAtlas() { }

	public static bool CheckIfRelated(UIAtlas 丒丄丈丌丘七丐丈丙, UIAtlas 丈不丝下丈与业丏丒) { }

	public float get_pixelSize() { }

	public bool get_premultipliedAlpha() { }

	public UIAtlas get_replacement() { }

	public List<UISpriteData> get_spriteList() { }

	public Material get_spriteMaterial() { }

	public Texture get_texture() { }

	public 丆不丆丐丈世丕东丏<String> GetListOfSprites() { }

	public 丆不丆丐丈世丕东丏<String> GetListOfSprites(string 不丒上七世丆专丁丒) { }

	public string GetRandomSprite(string 一丅丆下丐丐不丞丅) { }

	public UISpriteData GetSprite(string 丆万丘丑七专丆七且) { }

	public void MarkAsChanged() { }

	public void MarkSpriteListAsChanged() { }

	public void set_pixelSize(float 丒丂丐丘丂三丅丐丕) { }

	public void set_replacement(UIAtlas 丒丂丐丘丂三丅丐丕) { }

	public void set_spriteList(List<UISpriteData> 丒丂丐丘丂三丅丐丕) { }

	public void set_spriteMaterial(Material 丒丂丐丘丂三丅丐丕) { }

	public void SortAlphabetically() { }

	private bool 丂丛不专丄世三世不(UIAtlas 丏丌丆丈专丑世专与) { }

	private bool 东专丏且万丛丄丘丌() { }

}
