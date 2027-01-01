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

		internal int 丛丘丛不万不丗丏丙(UISpriteData s1, UISpriteData s2) { }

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

	private enum 丂丂丟丝丒万与不丙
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
	private 丂丂丟丝丒万与不丙 mCoordinates; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<Sprite> sprites; //Field offset: 0x48
	private int 丟一万业丕丁与丕丝; //Field offset: 0x50
	private Dictionary<string, int> 丐丛丅下七专一丛与; //Field offset: 0x58

	public Texture 丁丘丛丘万东丝丙丏
	{
		 get { } //Length: 195
	}

	public List<UISpriteData> 七丒丂丈专丝丂丛七
	{
		 get { } //Length: 166
		 set { } //Length: 141
	}

	public float 丄丟丂丅丙万三丛东
	{
		 get { } //Length: 130
		 set { } //Length: 182
	}

	public Material 万万三世不丒丅且不
	{
		 get { } //Length: 129
		 set { } //Length: 262
	}

	public bool 丏上丂三丕世丅世三
	{
		 get { } //Length: 347
	}

	public UIAtlas 世丏下丗业丆丅丘丙
	{
		 get { } //Length: 5
		 set { } //Length: 398
	}

	public UIAtlas() { }

	public static bool CheckIfRelated(UIAtlas 东丞丗下不丒丘丏不, UIAtlas 一万丏东丆丁七丂丑) { }

	public float get_pixelSize() { }

	public bool get_premultipliedAlpha() { }

	public UIAtlas get_replacement() { }

	public List<UISpriteData> get_spriteList() { }

	public Material get_spriteMaterial() { }

	public Texture get_texture() { }

	public 与丂一丂丄且下丂一<string> GetListOfSprites() { }

	public 与丂一丂丄且下丂一<string> GetListOfSprites(string 下一不丏丟丗丈丙丂) { }

	public string GetRandomSprite(string 三丂丈丄七丅丟丂三) { }

	public UISpriteData GetSprite(string 丐丆不丞丕东丂不一) { }

	public void MarkAsChanged() { }

	public void MarkSpriteListAsChanged() { }

	public void set_pixelSize(float 丁丗世下七丒丑丏丒) { }

	public void set_replacement(UIAtlas 丁丗世下七丒丑丏丒) { }

	public void set_spriteList(List<UISpriteData> 丁丗世下七丒丑丏丒) { }

	public void set_spriteMaterial(Material 丁丗世下七丒丑丏丒) { }

	public void SortAlphabetically() { }

	private bool 三丟丕且丌丏丆丘丑(UIAtlas 丐丗东且丅与下丐丝) { }

	private bool 丟专丙丅不丝与丗与() { }

}
