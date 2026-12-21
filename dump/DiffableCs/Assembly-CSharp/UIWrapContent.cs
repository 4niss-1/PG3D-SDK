//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Wrap Content")]
public class UIWrapContent : MonoBehaviour
{
	internal sealed class 丑东丗丟丕丛丑丝丂 : MulticastDelegate
	{

		public 丑东丗丟丕丛丑丝丂(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	internal sealed class 丝上下与丅丙丗上三 : MulticastDelegate
	{

		public 丝上下与丅丙丗上三(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(GameObject 东丂东下丂与下丂与, int 丏丌上三万丑丄丕上, int 丘业丐丞七万一三丅, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(GameObject 东丂东下丂与下丂与, int 丏丌上三万丑丄丕上, int 丘业丐丞七万一三丅) { }

	}

	public int itemSize; //Field offset: 0x20
	public bool cullContent; //Field offset: 0x24
	public bool CanOverrideRestrictWithingPanel; //Field offset: 0x25
	public int minIndex; //Field offset: 0x28
	public int maxIndex; //Field offset: 0x2C
	public 丝上下与丅丙丗上三 onInitializeItem; //Field offset: 0x30
	public 丑东丗丟丕丛丑丝丂 onStarted; //Field offset: 0x38
	protected Transform 业专丑万丘丂丑世七; //Field offset: 0x40
	protected UIPanel 三丌七一且与丝万丛; //Field offset: 0x48
	protected UIScrollView 丅丌丄不丑丆专七丘; //Field offset: 0x50
	protected bool 丗丆三下业丟丈丏丈; //Field offset: 0x58
	protected bool 丘丆世世业不丈业丟; //Field offset: 0x59
	protected List<Transform> 世一丂万世丘丕丄丑; //Field offset: 0x60

	public UIWrapContent() { }

	private void OnValidate() { }

	[ContextMenu("Sort Alphabetically")]
	public override void SortAlphabetically() { }

	[ContextMenu("Sort Based on Scroll Movement")]
	public override void SortBasedOnScrollMovement() { }

	[ContextMenu("Sort By positions")]
	public override void SortByPositions() { }

	protected override void Start() { }

	public override void WrapContent() { }

	protected override void 丌丈丕且丝世丂丗丙() { }

	protected bool 丐丒丞万丑且七丘不() { }

	protected override void 丐丙丈丈丅丝丕丐下(UIPanel 丂丟上下丏不丝丒一) { }

	protected override void 丟丒上丄三丁丞丕不(Transform 丂丛且丒且丈上不东, int 丄三东丂丘丅丅丄一) { }

}
