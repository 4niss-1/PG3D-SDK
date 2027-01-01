//Type is in global namespace

public abstract class UIRect : MonoBehaviour
{
	public class AnchorPoint
	{
		public Transform target; //Field offset: 0x10
		public float relative; //Field offset: 0x18
		public int absolute; //Field offset: 0x1C
		public UIRect rect; //Field offset: 0x20
		public Camera targetCam; //Field offset: 0x28

		public AnchorPoint() { }

		public AnchorPoint(float 丙丒丛万丒专专丕专) { }

		public void 丒万丁丞丛丑不东业(Transform 丄丝丑东丞丆丈不丞, float 丟丄丈丑丐丈东丒世) { }

		public Vector3[] 丒丌丈丒丗三下丒一(Transform 万丅丑且世丙业丗丏) { }

		public void 丒丞丈丞丅丁万丛丂(float 七丅专丌丝下三专丒, float 下且不丈丙丘丛专世, float 业万一丁三与七上三) { }

		public void 丒丞丈丞丅丁万丛丂(float 专且上丌三丗下下丕, float 丘丌丕丞丂三与丗丝, float 丕丝丈一丘专世丗丄, float 七丅专丌丝下三专丒, float 下且不丈丙丘丛专世, float 业万一丁三与七上三) { }

		public void 专上丌丕与七东丞七(float 丙丒丛万丒专专丕专, float 丏一丈丑丑万丒丂丞) { }

		public void 专上丌丕与七东丞七(Transform 世丐不世不东万丘丈, float 丙丒丛万丒专专丕专, float 丏一丈丑丑万丒丂丞) { }

		public void 丙丘上且下丟丁丕丑(Transform 丄丝丑东丞丆丈不丞, float 丟丄丈丑丐丈东丒世) { }

	}

	public enum 三不专与与丂东丗丕
	{
		OnEnable = 0,
		OnUpdate = 1,
		OnStart = 2,
	}

	protected static Vector3[] 且丆东东丆丂不丆业; //Field offset: 0x0
	public AnchorPoint leftAnchor; //Field offset: 0x20
	public AnchorPoint rightAnchor; //Field offset: 0x28
	public AnchorPoint bottomAnchor; //Field offset: 0x30
	public AnchorPoint topAnchor; //Field offset: 0x38
	public 三不专与与丂东丗丕 updateAnchors; //Field offset: 0x40
	protected GameObject 上上一丐丝三丗丛丛; //Field offset: 0x48
	protected Transform 丑上丁丞专丏下丘丝; //Field offset: 0x50
	protected 与丂一丂丄且下丂一<UIRect> 丄丝七丛丁上丒丂三; //Field offset: 0x58
	protected bool 丏丆丗丂不丆丐丁且; //Field offset: 0x60
	protected bool 世丟丁业不丟丄业丙; //Field offset: 0x61
	private bool 不丄业丘东与万上七; //Field offset: 0x62
	private int 丄丗丛丄丁东且丌且; //Field offset: 0x64
	private bool 七丕七丂丝丆不丐专; //Field offset: 0x68
	private UIRoot 业丌业与丛丙丁丂丐; //Field offset: 0x70
	private UIRect 专丛丛丝万一丅丄且; //Field offset: 0x78
	private bool 专七丙丕丙丒丁丅上; //Field offset: 0x80
	protected Camera 专丂丕丕丁专一上东; //Field offset: 0x88
	protected bool 一丐丟与丑三不下丂; //Field offset: 0x90
	public float finalAlpha; //Field offset: 0x94

	public abstract float 丁上丈丛丌丄专丏丆
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public UIRect 丄丝丑东丞丆丈不丞
	{
		 get { } //Length: 164
	}

	protected float 三丅与七丐丁丘丟丏
	{
		 get { } //Length: 1139
	}

	public abstract Vector3[] 丌一与丘一丛专丕丐
	{
		 get { } //Length: 0
	}

	public Transform 与上丏与下丛不东下
	{
		 get { } //Length: 124
	}

	public abstract Vector3[] 丏与三丘不丑丈东东
	{
		 get { } //Length: 0
	}

	public UIRoot 丐业业丝丈不丛丘丏
	{
		 get { } //Length: 242
	}

	public virtual bool 丒丄丞丄丛专丁丆丘
	{
		 get { } //Length: 157
	}

	public GameObject 丗丑七丒七三丌丆世
	{
		 get { } //Length: 124
	}

	public virtual bool 且丐丄丁丗且三三且
	{
		 get { } //Length: 3
	}

	public bool 世不丏与与且七丟丟
	{
		 get { } //Length: 299
	}

	public Camera 业业丄东丘丐丗丞丄
	{
		 get { } //Length: 48
	}

	public bool 东东丘不丝业丞丌丆
	{
		 get { } //Length: 270
	}

	public virtual bool 丝丗丑丙万与业上三
	{
		 get { } //Length: 157
	}

	private static UIRect() { }

	protected UIRect() { }

	protected virtual void Awake() { }

	public abstract float CalculateFinalAlpha(int 一丆三丈丙丁三不丐) { }

	public abstract float get_alpha() { }

	public Camera get_anchorCamera() { }

	public GameObject get_cachedGameObject() { }

	public Transform get_cachedTransform() { }

	public virtual bool get_canBeAnchored() { }

	public bool get_isAnchored() { }

	public virtual bool get_isAnchoredHorizontally() { }

	public virtual bool get_isAnchoredVertically() { }

	public bool get_isFullyAnchored() { }

	public abstract Vector3[] get_localCorners() { }

	public UIRect get_parent() { }

	public UIRoot get_root() { }

	public abstract Vector3[] get_worldCorners() { }

	public virtual Vector3[] GetSides(Transform 万丅丑且世丙业丗丏) { }

	public virtual void Invalidate(bool 丙下丗三七丏万丐丙) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void ParentHasChanged() { }

	public void ResetAnchors() { }

	[ContextMenu("Reset And Update Anchors")]
	public void ResetAndUpdateAnchors() { }

	public abstract void set_alpha(float 丁丗世下七丒丑丏丒) { }

	public void SetAnchor(GameObject 七丙丛丕丘七且丒不, int 专丗东三丕丛业业且, int 丄丘一丄丗丑且三丄, int 业七丛丌丐丅业丏丅, int 丈丁不七下丛丅一一) { }

	public void SetAnchor(GameObject 七丙丛丕丘七且丒不) { }

	public void SetAnchor(Transform 丕丙下丕丈世丒丒丑) { }

	public abstract void SetRect(float 丈丘专丁丒万丄丒丝, float 专丝丌不丞丁丕上丂, float 丟专七且丂丛丞专丌, float 丁丞丆丐丑不下丑世) { }

	protected void Start() { }

	public void Update() { }

	public void UpdateAnchors() { }

	protected virtual void 一丈丘一丛丆且下丄() { }

	private void 丅丐丐丅丆丁上三东(AnchorPoint 与业丗丛七东且丒丌) { }

	protected abstract void 丈下不丁丘丅丁丏丟() { }

	protected virtual void 上丐丁与丗七与与且() { }

	protected void 世上丒丙专丕万下丂(int 世业不丐七丛业丞下) { }

	protected abstract void 丘丞丂上丒业丅一上() { }

	protected Vector3 丙丈专丛丂丌丒与丂(AnchorPoint 丐丝且丛丏业丘七专, Transform 丞世丂丛不下世丄丂) { }

	protected float 东三业丟丒丟丐三丂() { }

}
