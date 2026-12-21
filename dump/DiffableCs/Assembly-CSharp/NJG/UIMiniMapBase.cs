namespace NJG;

public abstract class UIMiniMapBase : UIMapBase
{
	internal enum 万丐万丁丞丌丕世且 : int
	{
		ZoomIn = 0,
		ZoomOut = 1,
	}

	private static UIMiniMapBase 丘丒丌丒专万丒不七; //Field offset: 0x0
	public static UIMiniMapBase inst; //Field offset: 0x8
	public static Action<Vector3> onMapClick; //Field offset: 0x10
	public Vector3 targetAngle; //Field offset: 0x338
	public KeyCode lockKey; //Field offset: 0x344
	public GameObject northIcon; //Field offset: 0x348
	public KeyCode mapKey; //Field offset: 0x350
	public int overlayBorderOffset; //Field offset: 0x354
	private bool 丒三丒七丟丏丅世下; //Field offset: 0x358
	private GameObject 万业下专丐不东丏业; //Field offset: 0x360
	protected Vector2 丑一上万专丝丄与丏; //Field offset: 0x368
	protected Transform 丁丕东丄丄业三丆与; //Field offset: 0x370
	protected List<NJGMapItem> 丗上丞丝专一业丏丑; //Field offset: 0x378
	protected List<NJGMapItem> 丐与上三丐丌丒丕东; //Field offset: 0x380
	protected List<UIMapArrow> 丐上丒下万东万专丑; //Field offset: 0x388
	protected List<UIMapArrow> 丙丑丛三丈丌丌丒丅; //Field offset: 0x390
	private NJGMapItem 与丁丕东丞丅丆且世; //Field offset: 0x398
	protected int 丄业且丟业东丛丈不; //Field offset: 0x3A0
	private 丗与丙丏且丌丛丛丅 丁丝丌丌丞丘一丞专; //Field offset: 0x3A4
	private Vector2 下丆丛丁上丆一丛上; //Field offset: 0x3A8
	protected Vector3 万且业丝丐丏丑丘东; //Field offset: 0x3B0
	protected Vector3 与万万上丆丗丏丘丑; //Field offset: 0x3BC
	protected Vector3 且东丝下上上丅一专; //Field offset: 0x3C8
	protected Vector3 丗丄丙不丁丏专且丑; //Field offset: 0x3D4
	private float 丙丂丒丛丅三且丙专; //Field offset: 0x3E0
	private Vector3 东丘与世三丆业丑丗; //Field offset: 0x3E4
	private float 上东丛业丏丛专丂丏; //Field offset: 0x3F0
	private Vector2 业丟丒专丑丞丕丞丑; //Field offset: 0x3F4
	private float 不万专丅丆丂业丒丅; //Field offset: 0x3FC
	private float 下万丕丂与丈不丅与; //Field offset: 0x400
	private float 业丝丞且丆丅丆一丗; //Field offset: 0x404

	public Transform 丅丘丟一不东上丝万
	{
		 get { } //Length: 563
	}

	public static bool 丈一丝七世丈丝丈丙
	{
		 get { } //Length: 102
	}

	protected virtual Vector3 三下三丏丘丒东丆世
	{
		 get { } //Length: 75
	}

	protected UIMiniMapBase() { }

	protected virtual void Awake() { }

	public override void DeleteArrow(UIMapArrow 专丅丑且丟东世丙丟) { }

	public Transform get_arrowRoot() { }

	public static bool get_initialized() { }

	public bool IsExactVisible(Vector3 七万丁丞丒丒丘丛万) { }

	protected virtual void OnDestroy() { }

	public void ToggleWorldMap() { }

	protected virtual void Update() { }

	public override void UpdateAlignment() { }

	protected virtual void 丁丕不与丕一丅上丒(NJGMapItem 丂丛且丒且丈上不东) { }

	protected void 丄三一东万丞世丕世() { }

	protected virtual void 丌丆丛丗业丐七丄丌() { }

	protected virtual Vector3 不七丘丆下丕与丅丒() { }

	protected virtual Transform 丒丆丝丁与丙丟丗丙() { }

	protected bool 丗世丑丛下丁丑丐丌(Vector3 七万丁丞丒丒丘丛万) { }

	private bool 且丟丂丙世丘丑丆与(Vector3 七万丁丞丒丒丘丛万, Vector3 丒丄丈丌丘七丐丈丙, Vector3 丈不丝下丈与业丏丒, Vector3 丏丝业丗东下丁且七) { }

	protected override UIMapArrow 丙丆丏丂丕丗一丒丌(object 丅丗专丏丟丗丝丘丑) { }

	private Vector3 丛丛业丗丆丅丑上丘(float 且三业与丅一丐丒丝, float 丞丘丞丒丅三三丞丅, float 世且丕且专丐一丕丑, float 与丕一下丏丙一丆东) { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

	protected virtual void 丞丟丑一丂丂丌七丅(UIMapIconBase 丏上丒丑丈且丛东丘) { }

	protected virtual void 丟不下丅丛丙丘丝丘(Vector2 下丈丂专丑丅与丑丁) { }

	protected void 丟丕一世上业三丆下(UIMapIconBase 丏上丒丑丈且丛东丘, NJGMapItem 丂丛且丒且丈上不东, Vector3 业丅丌丑一丞丌丗丞) { }

}
