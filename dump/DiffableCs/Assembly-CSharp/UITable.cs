//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : UIWidgetContainer
{
	public enum 丂一且专上丕丑丁丁
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4,
	}

	public enum 丌丅丒七丏丙丁下丒
	{
		Down = 0,
		Up = 1,
	}

	public delegate 丗不七丏专丒丐上丛
	{

		public 丗不七丏专丒丐上丛(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public int columns; //Field offset: 0x20
	public 丌丅丒七丏丙丁下丒 direction; //Field offset: 0x24
	public 丂一且专上丕丑丁丁 sorting; //Field offset: 0x28
	public 丞丄丝丈丒丆不万丙 pivot; //Field offset: 0x2C
	public 丞丄丝丈丒丆不万丙 cellAlignment; //Field offset: 0x30
	public bool hideInactive; //Field offset: 0x34
	public bool keepWithinPanel; //Field offset: 0x35
	[Header("Rilisoft (костыль)")]
	public bool centerLastLine; //Field offset: 0x36
	public Vector2 padding; //Field offset: 0x38
	public 丗不七丏专丒丐上丛 onReposition; //Field offset: 0x40
	public Comparison<Transform> onCustomSort; //Field offset: 0x48
	protected UIPanel 丁丁丞下丈丁丝丕丒; //Field offset: 0x50
	protected bool 丂万丄万一丛下丄丒; //Field offset: 0x58
	protected bool 丗丅专下下丌一专一; //Field offset: 0x59

	public bool 东世丝丙丙专丅业丘
	{
		 set { } //Length: 19
	}

	public UITable() { }

	public List<Transform> GetChildList() { }

	protected virtual void LateUpdate() { }

	private void OnValidate() { }

	[ContextMenu("Execute")]
	public virtual void Reposition() { }

	public void set_repositionNow(bool 丁丗世下七丒丑丏丒) { }

	protected virtual void Start() { }

	protected virtual void 七万丒丈与丗丅不上() { }

	protected void 丒丙丟且不三丗丗七(List<Transform> 万东丛丒世丆丝丐与) { }

	protected virtual void 丗一丙丗一业专丒万(List<Transform> 丛东世三下丝丅丈丈) { }

}
