//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : UIWidgetContainer
{
	public enum 丂一且专上丕丑丁丁
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4,
	}

	public enum 丌上上丈丝丅丛丁丑
	{
		Horizontal = 0,
		Vertical = 1,
		CellSnap = 2,
	}

	public delegate 丗不七丏专丒丐上丛
	{

		public 丗不七丏专丒丐上丛(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public 丌上上丈丝丅丛丁丑 arrangement; //Field offset: 0x20
	public 丂一且专上丕丑丁丁 sorting; //Field offset: 0x24
	public 丞丄丝丈丒丆不万丙 pivot; //Field offset: 0x28
	public int maxPerLine; //Field offset: 0x2C
	public float cellWidth; //Field offset: 0x30
	public float cellHeight; //Field offset: 0x34
	public bool animateSmoothly; //Field offset: 0x38
	public bool hideInactive; //Field offset: 0x39
	public bool keepWithinPanel; //Field offset: 0x3A
	public 丗不七丏专丒丐上丛 onReposition; //Field offset: 0x40
	public Comparison<Transform> onCustomSort; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private bool sorted; //Field offset: 0x50
	protected bool 丗丅专下下丌一专一; //Field offset: 0x51
	protected UIPanel 丁丁丞下丈丁丝丕丒; //Field offset: 0x58
	protected bool 丂万丄万一丛下丄丒; //Field offset: 0x60

	public bool 东世丝丙丙专丅业丘
	{
		 set { } //Length: 19
	}

	public UIGrid() { }

	public void AddChild(Transform 丞世丂丛不下世丄丂) { }

	public void AddChild(Transform 丞世丂丛不下世丄丂, bool 丄丕丅丑丝丕上丒丟) { }

	public void ConstrainWithinPanel() { }

	public Transform GetChild(int 丒丐丑万丝丗七丕丑) { }

	public List<Transform> GetChildList() { }

	public List<Transform> GetChildList(string 与与丂业丈丆丐三丆) { }

	public int GetIndex(Transform 丞世丂丛不下世丄丂) { }

	private void OnValidate() { }

	public bool RemoveChild(Transform 丕丙下丕丈世丒丒丑) { }

	[ContextMenu("Execute")]
	public virtual void Reposition() { }

	public void set_repositionNow(bool 丁丗世下七丒丑丏丒) { }

	public static int SortByName(Transform 东丞丗下不丒丘丏不, Transform 一万丏东丆丁七丂丑) { }

	public static int SortHorizontal(Transform 东丞丗下不丒丘丏不, Transform 一万丏东丆丁七丂丑) { }

	public static int SortVertical(Transform 东丞丗下不丒丘丏不, Transform 一万丏东丆丁七丂丑) { }

	protected virtual void Start() { }

	protected virtual void Update() { }

	protected virtual void 七万丒丈与丗丅不上() { }

	protected virtual void 专丛丗一丒丈丁丅丁(List<Transform> 丛东世三下丝丅丈丈) { }

	protected virtual void 丗一丙丗一业专丒万(List<Transform> 丛东世三下丝丅丈丈) { }

}
