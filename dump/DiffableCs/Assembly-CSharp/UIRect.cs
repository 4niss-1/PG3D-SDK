//Type is in global namespace

public abstract class UIRect : MonoBehaviour
{
	internal class AnchorPoint
	{
		public Transform target; //Field offset: 0x10
		public float relative; //Field offset: 0x18
		public int absolute; //Field offset: 0x1C
		public UIRect rect; //Field offset: 0x20
		public Camera targetCam; //Field offset: 0x28

		public AnchorPoint() { }

		public AnchorPoint(float 丕丝丙丕丙丏丝丐三) { }

		public void 一下丘丑丛七与丆万(Transform 上丈丛丕丙三丆下丙, float 丞丟一丞丘与丒丐丙) { }

		public void 万下丈丈丈丕丒七与(float 丕丝丙丕丙丏丝丐三, float 丈不丙一丏丝丛世丆) { }

		public void 万下丈丈丈丕丒七与(Transform 丗丛与丝丂丟业上丗, float 丕丝丙丕丙丏丝丐三, float 丈不丙一丏丝丛世丆) { }

		public Vector3[] 万丟一不丄业丑丏东(Transform 且丂丙丑七丁丟丏下) { }

		public void 不丄丞丆丈且丁丆专(float 丅丈丙丞丞丐丁丙专, float 业丟丛与丅万三万丌, float 业三专上丒不丌不与) { }

		public void 不丄丞丆丈且丁丆专(float 丗业丑丁丁与下丘丗, float 丘丘一丛与丛三丞万, float 世丗丑专丘且丟丕专, float 丅丈丙丞丞丐丁丙专, float 业丟丛与丅万三万丌, float 业三专上丒不丌不与) { }

		public void 专丌七丟丞丕与丞丛(Transform 上丈丛丕丙三丆下丙, float 丞丟一丞丘与丒丐丙) { }

	}

	internal enum 且丙下一丘丈丂业三 : int
	{
		OnEnable = 0,
		OnUpdate = 1,
		OnStart = 2,
	}

	protected static Vector3[] 丘丙一丂下丌东丘业; //Field offset: 0x0
	public AnchorPoint leftAnchor; //Field offset: 0x20
	public AnchorPoint rightAnchor; //Field offset: 0x28
	public AnchorPoint bottomAnchor; //Field offset: 0x30
	public AnchorPoint topAnchor; //Field offset: 0x38
	public 且丙下一丘丈丂业三 updateAnchors; //Field offset: 0x40
	protected GameObject 丘丝七丑上丌丑丁且; //Field offset: 0x48
	protected Transform 业专丑万丘丂丑世七; //Field offset: 0x50
	protected 丆不丆丐丈世丕东丏<UIRect> 世一丂万世丘丕丄丑; //Field offset: 0x58
	protected bool 丘与上万丑专丅丁丌; //Field offset: 0x60
	protected bool 且七丝下丈丈丕三丛; //Field offset: 0x61
	private bool 不丐丘业专丏丑丌丙; //Field offset: 0x62
	private int 下丙业丞上丄下一丗; //Field offset: 0x64
	private bool 丙丗不一丈不丐不东; //Field offset: 0x68
	private UIRoot 丁专丛且丐东三丒丝; //Field offset: 0x70
	private UIRect 丂上且世丗丗丗与丒; //Field offset: 0x78
	private bool 万世一七丑丕丕且专; //Field offset: 0x80
	protected Camera 丅业丂不丄丌丐丞三; //Field offset: 0x88
	protected bool 丒专丝不世丞业丐万; //Field offset: 0x90
	public float finalAlpha; //Field offset: 0x94

	public bool 丁与丝不丑丆丑丏丐
	{
		 get { } //Length: 270
	}

	protected float 丁丙丟丕丝世丑丕东
	{
		 get { } //Length: 1139
	}

	public override bool 丂丌丟丏丟丛丛一万
	{
		 get { } //Length: 157
	}

	public abstract Vector3[] 万专丆丗且丙丒丙专
	{
		 get { } //Length: 0
	}

	public override bool 万丟万上丐三万七丐
	{
		 get { } //Length: 3
	}

	public UIRect 上丈丛丕丙三丆下丙
	{
		 get { } //Length: 164
	}

	public bool 下七专丛丒丄七丈丟
	{
		 get { } //Length: 299
	}

	public abstract float 丌丌丏丁一下丕丑业
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public override bool 丐丆丑丝丛丕丄丏丏
	{
		 get { } //Length: 157
	}

	public abstract Vector3[] 丒与丝丐丒丛丄丙丌
	{
		 get { } //Length: 0
	}

	public UIRoot 丘与与丌丕一丙丂且
	{
		 get { } //Length: 242
	}

	public Camera 丘专丝专丁丏丅且丑
	{
		 get { } //Length: 48
	}

	public GameObject 丛丌与丙业东世一丈
	{
		 get { } //Length: 124
	}

	public Transform 东丙七丁一丟丗世丑
	{
		 get { } //Length: 124
	}

	private static UIRect() { }

	protected UIRect() { }

	protected override void Awake() { }

	public abstract float CalculateFinalAlpha(int 上丗丗上丅不不丗且) { }

	public abstract float get_alpha() { }

	public Camera get_anchorCamera() { }

	public GameObject get_cachedGameObject() { }

	public Transform get_cachedTransform() { }

	public override bool get_canBeAnchored() { }

	public bool get_isAnchored() { }

	public override bool get_isAnchoredHorizontally() { }

	public override bool get_isAnchoredVertically() { }

	public bool get_isFullyAnchored() { }

	public abstract Vector3[] get_localCorners() { }

	public UIRect get_parent() { }

	public UIRoot get_root() { }

	public abstract Vector3[] get_worldCorners() { }

	public override Vector3[] GetSides(Transform 且丂丙丑七丁丟丏下) { }

	public override void Invalidate(bool 丞世丛下万且丅丈丂) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void ParentHasChanged() { }

	public void ResetAnchors() { }

	[ContextMenu("Reset And Update Anchors")]
	public void ResetAndUpdateAnchors() { }

	public abstract void set_alpha(float 丒丂丐丘丂三丅丐丕) { }

	public void SetAnchor(GameObject 东丂东下丂与下丂与, int 丙丘丄三丙丗丁丟丑, int 下丅三丑丅丙丛与世, int 丒丟丂与下丅丒丅丝, int 丂丗丄丝丆丑万丝丘) { }

	public void SetAnchor(GameObject 东丂东下丂与下丂与) { }

	public void SetAnchor(Transform 东世丂丗丄丏丁不丝) { }

	public abstract void SetRect(float 且三业与丅一丐丒丝, float 丞丘丞丒丅三三丞丅, float 业丙丕丒丈东万丙丘, float 丗丕丒丏业丐三丗丟) { }

	protected void Start() { }

	public void Update() { }

	public void UpdateAnchors() { }

	protected void 丁丘丝丁丝丈丄一丗(int 丐丈丙丟东丞与丝丌) { }

	protected float 丅丅丅丆上丕一下丏() { }

	protected override void 上下丞东丆丒丒丄三() { }

	private void 下丟下丅丁丙丐世三(AnchorPoint 丁丅丝专与万且丘丙) { }

	protected Vector3 世丒世丝东专与丄与(AnchorPoint 丟丐丛丙丆丆一丟丌, Transform 业万丗丞丑业丄丁丕) { }

	protected abstract void 丘专东专东丁丞丐丞() { }

	protected abstract void 东丗一丑丒丘丟丞丌() { }

	protected override void 东丙专丕业丆丟丑万() { }

}
