//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Wrap Content")]
public class UIWrapContent : MonoBehaviour
{
	public delegate 与丄丁东万万丈下丝
	{

		public 与丄丁东万万丈下丝(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, int 丏世丘丞丟丘丟丛世, int 丁七丑丂不丂七与上, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, int 丏世丘丞丟丘丟丛世, int 丁七丑丂不丂七与上) { }

	}

	public delegate 丕丘且丑丗七不丙丛
	{

		public 丕丘且丑丗七不丙丛(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public int itemSize; //Field offset: 0x20
	public bool cullContent; //Field offset: 0x24
	public bool CanOverrideRestrictWithingPanel; //Field offset: 0x25
	public int minIndex; //Field offset: 0x28
	public int maxIndex; //Field offset: 0x2C
	public 与丄丁东万万丈下丝 onInitializeItem; //Field offset: 0x30
	public 丕丘且丑丗七不丙丛 onStarted; //Field offset: 0x38
	protected Transform 丑上丁丞专丏下丘丝; //Field offset: 0x40
	protected UIPanel 丁丁丞下丈丁丝丕丒; //Field offset: 0x48
	protected UIScrollView 不东世丂且上一世丗; //Field offset: 0x50
	protected bool 七东与丂丌不三丑且; //Field offset: 0x58
	protected bool 丗丐丟下东丒万丅丟; //Field offset: 0x59
	protected List<Transform> 丄丝七丛丁上丒丂三; //Field offset: 0x60

	public UIWrapContent() { }

	private void OnValidate() { }

	[ContextMenu("Sort Alphabetically")]
	public virtual void SortAlphabetically() { }

	[ContextMenu("Sort Based on Scroll Movement")]
	public virtual void SortBasedOnScrollMovement() { }

	[ContextMenu("Sort By positions")]
	public virtual void SortByPositions() { }

	protected virtual void Start() { }

	public virtual void WrapContent() { }

	protected virtual void 七丅丞丘上东丈且与(Transform 丂一丈七丈丂且丂丑, int 丒丐丑万丝丗七丕丑) { }

	protected virtual void 丄专与丝丐世丑丗东(UIPanel 丘业丟丏丕丕丟丙与) { }

	protected virtual void 丌丘丞丏三业不一丆() { }

	protected bool 专丑三丁丈丒丅业业() { }

}
