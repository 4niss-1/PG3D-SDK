//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag and Drop Item")]
public class UIDragDropItem : MonoBehaviour
{
	public enum 上丙丆不丛下丌丒丑
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		PressAndHold = 3,
	}

	[CompilerGenerated]
	private sealed class 丘丄丝丆丈丙丟丒丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIDragDropItem <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丘丄丝丆丈丙丟丒丞(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public static List<UIDragDropItem> draggedItems; //Field offset: 0x0
	internal bool 丙丘与丆与丄丟丛世; //Field offset: 0x20
	public 上丙丆不丛下丌丒丑 restriction; //Field offset: 0x24
	public bool cloneOnDrag; //Field offset: 0x28
	[HideInInspector]
	public float pressAndHoldDelay; //Field offset: 0x2C
	public bool interactable; //Field offset: 0x30
	protected Transform 丑上丁丞专丏下丘丝; //Field offset: 0x38
	protected Transform 专丛丛丝万一丅丄且; //Field offset: 0x40
	protected Collider 丞丌且一专上业丕三; //Field offset: 0x48
	protected Collider2D 世丌七丗丑丄一丄三; //Field offset: 0x50
	protected UIButton 丟上丙七丒下丁且丌; //Field offset: 0x58
	protected UIRoot 业丌业与丛丙丁丂丐; //Field offset: 0x60
	protected UIGrid 丐世丅丙丐与丒丗下; //Field offset: 0x68
	protected UITable 丄丙丂丈丙丞丙丟丌; //Field offset: 0x70
	protected float 丙丑丛丙丁上丝丈一; //Field offset: 0x78
	protected UIDragScrollView 丂下丅丐与万世世丅; //Field offset: 0x80
	protected bool 且丁丂丗丌与丘丕丙; //Field offset: 0x88
	protected bool 与下丏丐丕业丈丐东; //Field offset: 0x89
	protected 丆一丅丁三丅业丌丙 丕专丞上丙丟一与万; //Field offset: 0x90

	private static UIDragDropItem() { }

	public UIDragDropItem() { }

	protected virtual void Awake() { }

	protected virtual void OnDisable() { }

	protected virtual void OnDrag(Vector2 delta) { }

	protected virtual void OnDragEnd() { }

	protected virtual void OnDragStart() { }

	protected virtual void OnEnable() { }

	protected virtual void OnPress(bool isPressed) { }

	protected virtual void Start() { }

	public virtual void StartDragging() { }

	public void StopDragging(GameObject 七丙丛丕丘七且丒不) { }

	protected virtual void Update() { }

	protected virtual void 一东丌丑丂下且丈丈(GameObject 业上丈一三丂丑丕丛) { }

	[IteratorStateMachine(typeof(丘丄丝丆丈丙丟丒丞))]
	protected IEnumerator 丁丞与丐世丙丙与丅() { }

	protected virtual void 七东专丈丈丒丟一丏() { }

	protected virtual void 上与万丑万上丈丝丑(GameObject 丌丟丄丕七三丅丂一) { }

	protected virtual void 丒丝丂七丑与丆且丕(Vector2 丝丛丑七丝丁丌三世) { }

	protected virtual void 专三丂丕丐专业丝丏() { }

}
