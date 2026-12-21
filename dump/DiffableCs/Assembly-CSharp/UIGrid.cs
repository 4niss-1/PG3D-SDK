//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : UIWidgetContainer
{
	internal enum 丂万上七丗丒丒丁上 : int
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4,
	}

	internal enum 不不万上丛三丙丕丅 : int
	{
		Horizontal = 0,
		Vertical = 1,
		CellSnap = 2,
	}

	internal sealed class 与丟世世且专业丕七 : MulticastDelegate
	{

		public 与丟世世且专业丕七(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	public 不不万上丛三丙丕丅 arrangement; //Field offset: 0x20
	public 丂万上七丗丒丒丁上 sorting; //Field offset: 0x24
	public 丗与丙丏且丌丛丛丅 pivot; //Field offset: 0x28
	public int maxPerLine; //Field offset: 0x2C
	public float cellWidth; //Field offset: 0x30
	public float cellHeight; //Field offset: 0x34
	public bool animateSmoothly; //Field offset: 0x38
	public bool hideInactive; //Field offset: 0x39
	public bool keepWithinPanel; //Field offset: 0x3A
	public 与丟世世且专业丕七 onReposition; //Field offset: 0x40
	public Comparison<Transform> onCustomSort; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private bool sorted; //Field offset: 0x50
	protected bool 丐专丈上下丈三东丐; //Field offset: 0x51
	protected UIPanel 三丌七一且与丝万丛; //Field offset: 0x58
	protected bool 丟世丆丄丝丘不东丑; //Field offset: 0x60

	public bool 专丗丞丗一丘丛三业
	{
		 set { } //Length: 19
	}

	public UIGrid() { }

	public void AddChild(Transform 业万丗丞丑业丄丁丕) { }

	public void AddChild(Transform 业万丗丞丑业丄丁丕, bool 丁丅七三一丆与丒一) { }

	public void ConstrainWithinPanel() { }

	public Transform GetChild(int 丄三东丂丘丅丅丄一) { }

	public List<Transform> GetChildList() { }

	public List<Transform> GetChildList(string 上下丆一丞丑业丟丅) { }

	public int GetIndex(Transform 业万丗丞丑业丄丁丕) { }

	private void OnValidate() { }

	public bool RemoveChild(Transform 东世丂丗丄丏丁不丝) { }

	[ContextMenu("Execute")]
	public override void Reposition() { }

	public void set_repositionNow(bool 丒丂丐丘丂三丅丐丕) { }

	public static int SortByName(Transform 丒丄丈丌丘七丐丈丙, Transform 丈不丝下丈与业丏丒) { }

	public static int SortHorizontal(Transform 丒丄丈丌丘七丐丈丙, Transform 丈不丝下丈与业丏丒) { }

	public static int SortVertical(Transform 丒丄丈丌丘七丐丈丙, Transform 丈不丝下丈与业丏丒) { }

	protected override void Start() { }

	protected override void Update() { }

	protected override void 丁丕丝专丒丄世丟丑(List<Transform> 且七且丄上丌丂上东) { }

	protected override void 七丛下丂丁世丗丞丘(List<Transform> 且七且丄上丌丂上东) { }

	protected override void 丄丁一丒一丅业丝丒() { }

}
