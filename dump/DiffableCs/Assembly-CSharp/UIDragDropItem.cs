//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag and Drop Item")]
public class UIDragDropItem : MonoBehaviour
{
	internal enum 丄万丒丝世丗丗万丁 : int
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		PressAndHold = 3,
	}

	[CompilerGenerated]
	private sealed class 丕丂不丒丘丟丙专丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIDragDropItem <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丕丂不丒丘丟丙专丑(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public static List<UIDragDropItem> draggedItems; //Field offset: 0x0
	internal bool 丕丒丙不世丂丌上东; //Field offset: 0x20
	public 丄万丒丝世丗丗万丁 restriction; //Field offset: 0x24
	public bool cloneOnDrag; //Field offset: 0x28
	[HideInInspector]
	public float pressAndHoldDelay; //Field offset: 0x2C
	public bool interactable; //Field offset: 0x30
	protected Transform 业专丑万丘丂丑世七; //Field offset: 0x38
	protected Transform 丂上且世丗丗丗与丒; //Field offset: 0x40
	protected Collider 下丛丘且丒三丑丗丌; //Field offset: 0x48
	protected Collider2D 丅上丐与丑丑丏三且; //Field offset: 0x50
	protected UIButton 东丄丕丒丈丈与丝丛; //Field offset: 0x58
	protected UIRoot 丁专丛且丐东三丒丝; //Field offset: 0x60
	protected UIGrid 丒丗与上丂丈三丈丕; //Field offset: 0x68
	protected UITable 七不丗丄一丕丐丐丅; //Field offset: 0x70
	protected float 丌万三与丄三与丆丂; //Field offset: 0x78
	protected UIDragScrollView 世东业万三丌丆丑万; //Field offset: 0x80
	protected bool 丕丗业丄丛专丟丕丆; //Field offset: 0x88
	protected bool 丅丞业丗业下丕丆三; //Field offset: 0x89
	protected 丟丆丁丒丄丗丂与专 丟丑丕下专丈丕下业; //Field offset: 0x90

	private static UIDragDropItem() { }

	public UIDragDropItem() { }

	protected override void Awake() { }

	protected override void OnDisable() { }

	protected override void OnDrag(Vector2 delta) { }

	protected override void OnDragEnd() { }

	protected override void OnDragStart() { }

	protected override void OnEnable() { }

	protected override void OnPress(bool isPressed) { }

	protected override void Start() { }

	public override void StartDragging() { }

	public void StopDragging(GameObject 东丂东下丂与下丂与) { }

	protected override void Update() { }

	[IteratorStateMachine(typeof(丕丂不丒丘丟丙专丑))]
	protected IEnumerator 上丙下世世丛与丗丗() { }

	protected override void 丌丅丞世丘丑丌万丂(GameObject 丞且世下三丝丂丅下) { }

	protected override void 不下丞丂丝丑业一丅(Vector2 世丙丅丙业丛七丆上) { }

	protected override void 与不上七万三丞丘丕(GameObject 丝下丈丒上丟上七万) { }

	protected override void 丕丒丐丗上东丆丞不() { }

	protected override void 丕世丏丙下东且丈万() { }

}
