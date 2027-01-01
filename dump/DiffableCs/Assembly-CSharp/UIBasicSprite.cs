//Type is in global namespace

public abstract class UIBasicSprite : UIWidget
{
	public enum 万丗丑东丐与丟下业
	{
		Simple = 0,
		Sliced = 1,
		Tiled = 2,
		Filled = 3,
		Advanced = 4,
	}

	public enum 与丂业东下丏丄东一
	{
		Horizontal = 0,
		Vertical = 1,
		Radial90 = 2,
		Radial180 = 3,
		Radial360 = 4,
	}

	public enum 与丙丝丏三丅丒丁丅
	{
		Invisible = 0,
		Sliced = 1,
		Tiled = 2,
	}

	public enum 专丞丌丐丑丄上上且
	{
		Nothing = 0,
		Horizontally = 1,
		Vertically = 2,
		Both = 3,
	}

	protected static Vector2[] 丕丑丐丕业丌不丟业; //Field offset: 0x0
	protected static Vector2[] 世丘丂下丒专丑七丌; //Field offset: 0x8
	[HideInInspector]
	[SerializeField]
	protected 万丗丑东丐与丟下业 mType; //Field offset: 0x180
	[HideInInspector]
	[SerializeField]
	protected 与丂业东下丏丄东一 mFillDirection; //Field offset: 0x184
	[HideInInspector]
	[Range(0, 1)]
	[SerializeField]
	protected float mFillAmount; //Field offset: 0x188
	[HideInInspector]
	[SerializeField]
	protected bool mInvert; //Field offset: 0x18C
	[HideInInspector]
	[SerializeField]
	protected 专丞丌丐丑丄上上且 mFlip; //Field offset: 0x190
	private Rect 丌丄丟丂不业三不世; //Field offset: 0x194
	private Rect 丘东丘丑世上丑与业; //Field offset: 0x1A4
	public 与丙丝丏三丅丒丁丅 centerType; //Field offset: 0x1B4
	public 与丙丝丏三丅丒丁丅 leftType; //Field offset: 0x1B8
	public 与丙丝丏三丅丒丁丅 rightType; //Field offset: 0x1BC
	public 与丙丝丏三丅丒丁丅 bottomType; //Field offset: 0x1C0
	public 与丙丝丏三丅丒丁丅 topType; //Field offset: 0x1C4

	private Color32 丄丞丝丂丁三不丕丛
	{
		 get { } //Length: 532
	}

	public virtual float 丄丟丂丅丙万三丛东
	{
		 get { } //Length: 9
	}

	public bool 上丛丐东丌一丒丗丑
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public virtual bool 丏上丂三丕世丅世三
	{
		 get { } //Length: 3
	}

	public override int 丐丌与丄与丞丟东丕
	{
		 get { } //Length: 207
	}

	public bool 丒丆丅丄万世丒丟丁
	{
		 get { } //Length: 97
	}

	public 专丞丌丐丑丄上上且 专丟与丝丒丕丂丕丈
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	private Vector4 世丛丐专且丑丟丗丄
	{
		 get { } //Length: 442
	}

	public float 丘丐东且不丙丄不下
	{
		 get { } //Length: 9
		 set { } //Length: 57
	}

	public 与丂业东下丏丄东一 东世三丄世一下丙丞
	{
		 get { } //Length: 7
		 set { } //Length: 19
	}

	public override int 丝丂下且丅丆丁丛且
	{
		 get { } //Length: 211
	}

	public virtual 万丗丑东丐与丟下业 丝下专丂下与丛东丏
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	private static UIBasicSprite() { }

	protected UIBasicSprite() { }

	public float get_fillAmount() { }

	public 与丂业东下丏丄东一 get_fillDirection() { }

	public 专丞丌丐丑丄上上且 get_flip() { }

	public bool get_hasBorder() { }

	public bool get_invert() { }

	public override int get_minHeight() { }

	public override int get_minWidth() { }

	public virtual float get_pixelSize() { }

	public virtual bool get_premultipliedAlpha() { }

	public virtual 万丗丑东丐与丟下业 get_type() { }

	public void set_fillAmount(float 丁丗世下七丒丑丏丒) { }

	public void set_fillDirection(与丂业东下丏丄东一 丁丗世下七丒丑丏丒) { }

	public void set_flip(专丞丌丐丑丄上上且 丁丗世下七丒丑丏丒) { }

	public void set_invert(bool 丁丗世下七丒丑丏丒) { }

	public virtual void set_type(万丗丑东丐与丟下业 丁丗世下七丒丑丏丒) { }

	private Vector4 丈丑丘丂七上万丛万() { }

	private void 丈丘丌东七丐一三丄(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

	protected void 三丙丁丟七丘不世丆(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东, Rect 丌下东丟丁丟丆万三, Rect 丟专世丕丟丞丐丏万) { }

	private static void 三丙丁丟七丘不世丆(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东, float 上丌丂不下丛七丅业, float 业东丆下丈丘专丘业, float 下丕且丄丞一丘丌一, float 世不丒丏东丁丑东一, float 丝丆丟下东丐丛丗且, float 世一丂万丏丈丘万丐, float 丗一丘七世不丆东丏, float 丙七丏七丐丟丘丒东, Color 世丈与丂丙丟丁丆专) { }

	private void 丕丄世丌下不丝丈丅(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

	private static bool 丕丗丌东丞丄丌丏丅(Vector2[] 世丆七下丛丕丐丆丅, Vector2[] 上与丒丒丑丙丆丑丂, float 上丗丏丂一专丆东丙, bool 上丛丐东丌一丒丗丑, int 丞不丅与丞专且业丝) { }

	private static void 丕丗丌东丞丄丌丏丅(Vector2[] 世丆七下丛丕丐丆丅, float 丏丘丂与丟丘七丗世, float 三丈丙丗丈且丕丐丒, bool 上丛丐东丌一丒丗丑, int 丞不丅与丞专且业丝) { }

	private Color32 丙七丈世丑且不丄丈() { }

	private void 丛丞丏丞丑丌一与丞(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

	private void 东丞不丆丐世下一一(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

	private void 丟丄与丁丏丝丆丙丆(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

}
