//Type is in global namespace

public abstract class UIBasicSprite : UIWidget
{
	internal enum 丌丘不七东与下与丂 : int
	{
		Invisible = 0,
		Sliced = 1,
		Tiled = 2,
	}

	internal enum 与丆三丗丑三七下丙 : int
	{
		Simple = 0,
		Sliced = 1,
		Tiled = 2,
		Filled = 3,
		Advanced = 4,
	}

	internal enum 丘一丆世东丝丏万世 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Radial90 = 2,
		Radial180 = 3,
		Radial360 = 4,
	}

	internal enum 丞丐丑丐万三丕三丟 : int
	{
		Nothing = 0,
		Horizontally = 1,
		Vertically = 2,
		Both = 3,
	}

	protected static Vector2[] 丐丕丆业世东丟万万; //Field offset: 0x0
	protected static Vector2[] 丘三丌一丛丕三丈东; //Field offset: 0x8
	[HideInInspector]
	[SerializeField]
	protected 与丆三丗丑三七下丙 mType; //Field offset: 0x180
	[HideInInspector]
	[SerializeField]
	protected 丘一丆世东丝丏万世 mFillDirection; //Field offset: 0x184
	[HideInInspector]
	[Range(0, 1)]
	[SerializeField]
	protected float mFillAmount; //Field offset: 0x188
	[HideInInspector]
	[SerializeField]
	protected bool mInvert; //Field offset: 0x18C
	[HideInInspector]
	[SerializeField]
	protected 丞丐丑丐万三丕三丟 mFlip; //Field offset: 0x190
	private Rect 东丆丆业丁一不丄与; //Field offset: 0x194
	private Rect 专丂丟丏丕丆上且丙; //Field offset: 0x1A4
	public 丌丘不七东与下与丂 centerType; //Field offset: 0x1B4
	public 丌丘不七东与下与丂 leftType; //Field offset: 0x1B8
	public 丌丘不七东与下与丂 rightType; //Field offset: 0x1BC
	public 丌丘不七东与下与丂 bottomType; //Field offset: 0x1C0
	public 丌丘不七东与下与丂 topType; //Field offset: 0x1C4

	public 丞丐丑丐万三丕三丟 七丁丘业与丕丟不丄
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public virtual int 七七丂丅丙且上下业
	{
		 get { } //Length: 207
	}

	public float 丅丞丅东丂且丑丂丘
	{
		 get { } //Length: 9
		 set { } //Length: 57
	}

	public override float 丆丟丏丑丅丈丏丏丑
	{
		 get { } //Length: 9
	}

	public bool 丈丕丂一丘且万丛丐
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public bool 上下丒三丑三丈丙丘
	{
		 get { } //Length: 97
	}

	private Color32 上东三七丞丆丙上丑
	{
		private get { } //Length: 532
	}

	public virtual int 丑业丞不一世丅丅丐
	{
		 get { } //Length: 211
	}

	public 丘一丆世东丝丏万世 专七丝丝丞万丐丏丝
	{
		 get { } //Length: 7
		 set { } //Length: 19
	}

	public override bool 丗三丙上丟万丝万丝
	{
		 get { } //Length: 3
	}

	private Vector4 丘与丕不丙业丒丏下
	{
		private get { } //Length: 442
	}

	public override 与丆三丗丑三七下丙 丟丆丆丐丝丙万丑且
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	private static UIBasicSprite() { }

	protected UIBasicSprite() { }

	public float get_fillAmount() { }

	public 丘一丆世东丝丏万世 get_fillDirection() { }

	public 丞丐丑丐万三丕三丟 get_flip() { }

	public bool get_hasBorder() { }

	public bool get_invert() { }

	public virtual int get_minHeight() { }

	public virtual int get_minWidth() { }

	public override float get_pixelSize() { }

	public override bool get_premultipliedAlpha() { }

	public override 与丆三丗丑三七下丙 get_type() { }

	public void set_fillAmount(float 丒丂丐丘丂三丅丐丕) { }

	public void set_fillDirection(丘一丆世东丝丏万世 丒丂丐丘丂三丅丐丕) { }

	public void set_flip(丞丐丑丐万三丕三丟 丒丂丐丘丂三丅丐丕) { }

	public void set_invert(bool 丒丂丐丘丂三丅丐丕) { }

	public override void set_type(与丆三丗丑三七下丙 丒丂丐丘丂三丅丐丕) { }

	private void 丁丞丈业丏丆丛且万(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	private void 丆丞七东丌下丁下丄(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	private Color32 三下东丏专万丏上与() { }

	private void 与丙丏业丗丆丐丏不(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	protected void 丐三丆丅上世丆丑丛(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一, Rect 不丕丗且专世七万丈, Rect 丐丅丛丁丅上且业丏) { }

	private static void 丐三丆丅上世丆丑丛(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一, float 东且且丄下世业丛丕, float 丅七丛丞世业丁丞丝, float 丄下丁丁与丂丐丌丑, float 丑下专丘丑丟丛专丙, float 一丛与丂丒丂丐不上, float 丁丁三丄七万世七丈, float 不丒丒丌丈丛丑与丅, float 上丗丂丌业七不业丑, Color 专世丅世且三东丟丏) { }

	private static bool 丛东七丆丁一下丁丝(Vector2[] 丑丌不丐丐专下东丂, Vector2[] 三丛一丐丆丞七丟丏, float 上万业丂上世三丆万, bool 丈丕丂一丘且万丛丐, int 七丗丝专丆丂丟东丟) { }

	private static void 丛东七丆丁一下丁丝(Vector2[] 丑丌不丐丐专下东丂, float 丌万不丌丄丛丌丑业, float 丕丌与丌且三丐丏丏, bool 丈丕丂一丘且万丛丐, int 七丗丝专丆丂丟东丟) { }

	private void 东专东丅丐丈丅丂丄(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	private void 东业丅万丆且丏丄丄(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	private Vector4 丞丌不丅下上东万丞() { }

}
