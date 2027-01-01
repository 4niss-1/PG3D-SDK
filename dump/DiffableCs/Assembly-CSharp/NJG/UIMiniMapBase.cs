namespace NJG;

public abstract class UIMiniMapBase : UIMapBase
{
	public enum 一丘丙三七丗丝丆丒
	{
		ZoomIn = 0,
		ZoomOut = 1,
	}

	private static UIMiniMapBase 与上丐丅丂业万丒丈; //Field offset: 0x0
	public static UIMiniMapBase inst; //Field offset: 0x8
	public static Action<Vector3> onMapClick; //Field offset: 0x10
	public Vector3 targetAngle; //Field offset: 0x338
	public KeyCode lockKey; //Field offset: 0x344
	public GameObject northIcon; //Field offset: 0x348
	public KeyCode mapKey; //Field offset: 0x350
	public int overlayBorderOffset; //Field offset: 0x354
	private bool 七一丛丙上与与丆丕; //Field offset: 0x358
	private GameObject 丄丂三不业丐丄丆丗; //Field offset: 0x360
	protected Vector2 专三丟丟丆专丆世丌; //Field offset: 0x368
	protected Transform 且丁丛世丐丗不丂丒; //Field offset: 0x370
	protected List<NJGMapItem> 丟上七丄上丞丆丌丈; //Field offset: 0x378
	protected List<NJGMapItem> 丛丈万丟丝丄与不丞; //Field offset: 0x380
	protected List<UIMapArrow> 丌丞丐丐丒丕丈丞一; //Field offset: 0x388
	protected List<UIMapArrow> 世丟丗丈东丘不一七; //Field offset: 0x390
	private NJGMapItem 七丕且七丒丗与丏丟; //Field offset: 0x398
	protected int 丕一上丈丑丘丅丐丌; //Field offset: 0x3A0
	private 丞丄丝丈丒丆不万丙 上丁丁丞丛丙专丟丁; //Field offset: 0x3A4
	private Vector2 丟东丕丌与下丞七世; //Field offset: 0x3A8
	protected Vector3 丌丛万丄万一丄世丂; //Field offset: 0x3B0
	protected Vector3 且下业丑丂七丆且丏; //Field offset: 0x3BC
	protected Vector3 不与丑丘丏下丟世丈; //Field offset: 0x3C8
	protected Vector3 不丞丗上丛东丟丟世; //Field offset: 0x3D4
	private float 丑丟不丐丛丙一丏丕; //Field offset: 0x3E0
	private Vector3 下丑万丆丝下丝丂下; //Field offset: 0x3E4
	private float 丞丆七丐丁七专世丈; //Field offset: 0x3F0
	private Vector2 专丞丞东丗丒丛世世; //Field offset: 0x3F4
	private float 丌丗丄世丘下丌七丐; //Field offset: 0x3FC
	private float 一丅业一七三一丒丛; //Field offset: 0x400
	private float 丆世丄丛业丞一一上; //Field offset: 0x404

	public Transform 丗世世丈丛丕下丘丙
	{
		 get { } //Length: 563
	}

	protected override Vector3 丕丐七与三东业业丄
	{
		 get { } //Length: 75
	}

	public static bool 丘丄丆丅三丅丂丞丈
	{
		 get { } //Length: 166
	}

	protected UIMiniMapBase() { }

	protected override void Awake() { }

	public virtual void DeleteArrow(UIMapArrow 丕丝丅丝丗丟下丕丆) { }

	public Transform get_arrowRoot() { }

	public static bool get_initialized() { }

	public bool IsExactVisible(Vector3 丘丘丒下且七下丄丁) { }

	protected override void OnDestroy() { }

	public void ToggleWorldMap() { }

	protected override void Update() { }

	public virtual void UpdateAlignment() { }

	protected void 丂丒下丂丕丗丏丏下() { }

	protected override void 丂丒业且丛不丈丁东(Vector2 丞且丒丅丐东丞丌丌) { }

	protected override void 万七丏丑丏丈不丐丒(UIMapIconBase 世业丅一七丝上丗丂) { }

	protected override Transform 丈万世丐丛七万下丞() { }

	protected override void 丈下不丁丘丅丁丏丟() { }

	private Vector3 与专世丟丒丗丆一丕(float 丈丘专丁丒万丄丒丝, float 专丝丌不丞丁丕上丂, float 丞丗专丝东丅丛业下, float 七丆丅丑丞不丙丆丐) { }

	protected override Vector3 与且丛丌丗下东且与() { }

	protected virtual UIMapArrow 丏一与丞丟业七丒东(Object 丕丟三万丘丕与三丒) { }

	protected void 丐不丕七三世丏丐丂(UIMapIconBase 世业丅一七丝上丗丂, NJGMapItem 丂一丈七丈丂且丂丑, Vector3 丅丞丄丑丆丄上丄丅) { }

	private bool 专丅不丈且与丒万丌(Vector3 丘丘丒下且七下丄丁, Vector3 东丞丗下不丒丘丏不, Vector3 一万丏东丆丁七丂丑, Vector3 丌丛丘业丁丅丑丂丈) { }

	protected override void 丗丕不世丙丙丛丗不() { }

	protected bool 丗丛七世东丅丅不丒(Vector3 丘丘丒下且七下丄丁) { }

	protected override void 业丒下丛丈七丌上丘(NJGMapItem 丂一丈七丈丂且丂丑) { }

}
