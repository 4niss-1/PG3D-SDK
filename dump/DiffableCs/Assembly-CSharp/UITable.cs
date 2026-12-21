//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : UIWidgetContainer
{
	internal enum 丂万上七丗丒丒丁上 : int
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4,
	}

	internal sealed class 与丟世世且专业丕七 : MulticastDelegate
	{

		public 与丟世世且专业丕七(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	internal enum 东丂丁丏专且上丙与 : int
	{
		Down = 0,
		Up = 1,
	}

	public int columns; //Field offset: 0x20
	public 东丂丁丏专且上丙与 direction; //Field offset: 0x24
	public 丂万上七丗丒丒丁上 sorting; //Field offset: 0x28
	public 丗与丙丏且丌丛丛丅 pivot; //Field offset: 0x2C
	public 丗与丙丏且丌丛丛丅 cellAlignment; //Field offset: 0x30
	public bool hideInactive; //Field offset: 0x34
	public bool keepWithinPanel; //Field offset: 0x35
	[Header("Rilisoft (костыль)")]
	public bool centerLastLine; //Field offset: 0x36
	public Vector2 padding; //Field offset: 0x38
	public 与丟世世且专业丕七 onReposition; //Field offset: 0x40
	public Comparison<Transform> onCustomSort; //Field offset: 0x48
	protected UIPanel 三丌七一且与丝万丛; //Field offset: 0x50
	protected bool 丟世丆丄丝丘不东丑; //Field offset: 0x58
	protected bool 丐专丈上下丈三东丐; //Field offset: 0x59

	public bool 专丗丞丗一丘丛三业
	{
		 set { } //Length: 19
	}

	public UITable() { }

	public List<Transform> GetChildList() { }

	protected override void LateUpdate() { }

	private void OnValidate() { }

	[ContextMenu("Execute")]
	public override void Reposition() { }

	public void set_repositionNow(bool 丒丂丐丘丂三丅丐丕) { }

	protected override void Start() { }

	protected override void 七丛下丂丁世丗丞丘(List<Transform> 且七且丄上丌丂上东) { }

	protected override void 丄丁一丒一丅业丝丒() { }

	protected void 专丙丁不丘丄业丟一(List<Transform> 丘丏且且丁丐不丁一) { }

}
