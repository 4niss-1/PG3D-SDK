//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Scroll View")]
[ExecuteInEditMode]
[RequireComponent(typeof(UIPanel))]
public class UIScrollView : MonoBehaviour
{
	internal sealed class 七丅一丂不业丆丐不 : MulticastDelegate
	{

		public 七丅一丂不业丆丐不(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	internal enum 丈上下丌丁上且丒万 : int
	{
		Always = 0,
		OnlyIfNeeded = 1,
		WhenDragging = 2,
	}

	internal enum 不丏不丕上东丈丟丄 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Unrestricted = 2,
		Custom = 3,
	}

	internal enum 丐丆不丟丛丗丂丌专 : int
	{
		None = 0,
		Momentum = 1,
		MomentumAndSpring = 2,
	}

	public static 丆不丆丐丈世丕东丏<UIScrollView> list; //Field offset: 0x0
	[CompilerGenerated]
	private Action<Boolean> 丟万丟七上丛专丆专; //Field offset: 0x20
	internal Action<Boolean> 丘三上丞三丌丛专且; //Field offset: 0x28
	public 不丏不丕上东丈丟丄 movement; //Field offset: 0x30
	public 丐丆不丟丛丗丂丌专 dragEffect; //Field offset: 0x34
	public bool restrictWithinPanel; //Field offset: 0x38
	public bool disableDragIfFits; //Field offset: 0x39
	public bool smoothDragStart; //Field offset: 0x3A
	public bool iOSDragEmulation; //Field offset: 0x3B
	public float scrollWheelFactor; //Field offset: 0x3C
	public float momentumAmount; //Field offset: 0x40
	public float dampenStrength; //Field offset: 0x44
	public UIProgressBar horizontalScrollBar; //Field offset: 0x48
	public UIProgressBar verticalScrollBar; //Field offset: 0x50
	public 丈上下丌丁上且丒万 showScrollBars; //Field offset: 0x58
	public Vector2 customMovement; //Field offset: 0x5C
	public 丗与丙丏且丌丛丛丅 contentPivot; //Field offset: 0x64
	public 七丅一丂不业丆丐不 onDragStarted; //Field offset: 0x68
	public 七丅一丂不业丆丐不 onDragFinished; //Field offset: 0x70
	public 七丅一丂不业丆丐不 onMomentumMove; //Field offset: 0x78
	public 七丅一丂不业丆丐不 onStoppedMoving; //Field offset: 0x80
	public 七丅一丂不业丆丐不 ScrollbarUpdating; //Field offset: 0x88
	[HideInInspector]
	[SerializeField]
	private Vector3 scale; //Field offset: 0x90
	[HideInInspector]
	[SerializeField]
	private Vector2 relativePositionOnReset; //Field offset: 0x9C
	protected Transform 业专丑万丘丂丑世七; //Field offset: 0xA8
	protected UIPanel 三丌七一且与丝万丛; //Field offset: 0xB0
	protected Plane 丁丗丞丝丛业丟丌丁; //Field offset: 0xB8
	protected Vector3 专丌丁三丒丝丑世丁; //Field offset: 0xC8
	protected bool 丕丗业丄丛专丟丕丆; //Field offset: 0xD4
	protected Vector3 一丄丑丑丒丌不万丛; //Field offset: 0xD8
	protected float 丅丌丄不丑丆专七丘; //Field offset: 0xE4
	protected Bounds 专丈丛丟丈东不丆丌; //Field offset: 0xE8
	protected bool 丘万上丈丗且丗丛丄; //Field offset: 0x100
	protected bool 丂丂丏丕七丛丆七上; //Field offset: 0x101
	protected bool 专万业三丛丑丙丅丗; //Field offset: 0x102
	protected int 上一丙不丗下丘丒业; //Field offset: 0x104
	protected Vector2 万丗专丗丘丙丌万七; //Field offset: 0x108
	protected bool 业七专丂丒上丏且丏; //Field offset: 0x110
	public float moveRelativeValue; //Field offset: 0x114
	public bool constrained; //Field offset: 0x118
	public bool isExtended; //Field offset: 0x119
	[CompilerGenerated]
	private bool <丈三丛丝丏丅丞不丈>k__BackingField; //Field offset: 0x11A
	private bool 丒专丝不世丞业丐万; //Field offset: 0x11B
	[HideInInspector]
	public UICenterOnChild centerOnChild; //Field offset: 0x120
	private float 一东三上丘丆丘丟丘; //Field offset: 0x128

	internal event Action<Boolean> 丟万丟七上丛专丆专
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public UIPanel 丂丟上下丏不丝丒一
	{
		 get { } //Length: 8
	}

	public bool 万丐丏丆丅与一丐丞
	{
		 get { } //Length: 20
	}

	public override Bounds 与不丟不丞下且丝丟
	{
		 get { } //Length: 147
	}

	public Vector3 丒不东不万世七丞丛
	{
		 get { } //Length: 25
		 set { } //Length: 29
	}

	public override bool 丗丕东丄丏业丁丒下
	{
		 get { } //Length: 134
	}

	public override bool 丕丄三丛三三丐丆且
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool 世丂丝丕业丌丕上不
	{
		 get { } //Length: 565
	}

	public bool 丘丟七丘一一丏丝业
	{
		 get { } //Length: 8
	}

	public bool 丝丙万丛与与丒业丛
	{
		 get { } //Length: 39
	}

	public override bool 丞丟丁丕丙丝丛丕丌
	{
		 get { } //Length: 132
	}

	public bool 丟丄丗丟东丅丂上丒
	{
		 get { } //Length: 39
	}

	private static UIScrollView() { }

	public UIScrollView() { }

	private void Awake() { }

	public void DisableSpring() { }

	public void Drag() { }

	public override Bounds get_bounds() { }

	public bool get_canMoveHorizontally() { }

	public bool get_canMoveVertically() { }

	public Vector3 get_currentMomentum() { }

	[CompilerGenerated]
	public override bool get_disableMoving() { }

	public bool get_isDragging() { }

	public bool get_isPressed() { }

	public UIPanel get_panel() { }

	public override bool get_shouldMove() { }

	public override bool get_shouldMoveHorizontally() { }

	public override bool get_shouldMoveVertically() { }

	public void InvalidateBounds() { }

	private void LateUpdate() { }

	[ContextMenu("Log Bounds")]
	public override void LogBounds() { }

	[ContextMenu("Move Relative On Value")]
	public void Move() { }

	public void MoveAbsolute(Vector3 丈不丙一丏丝丛世丆) { }

	public override void MoveRelative(Vector3 丕丝丙丕丙丏丝丐三) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnPan(Vector2 世丙丅丙业丛七丆上) { }

	public void OnScrollBar() { }

	public void Press(bool 东丕与丒丅不丟丈上) { }

	[ContextMenu("Reset Clipping Position")]
	public void ResetPosition() { }

	[ContextMenu("Restrict")]
	public void Restrict() { }

	public bool RestrictWithinBounds(bool 丈丏一丒丑丈丄东丗) { }

	public bool RestrictWithinBounds(bool 丈丏一丒丑丈丄东丗, bool 万丙上丗丙丅七丄丕, bool 丌上七丏丂且万丝丑) { }

	public void Scroll(float 世丙丅丙业丛七丆上) { }

	public void ScrollStick(Vector2 世丙丅丙业丛七丆上) { }

	public void set_currentMomentum(Vector3 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void set_disableMoving(bool 丒丂丐丘丂三丅丐丕) { }

	public override void SetDragAmount(float 且三业与丅一丐丒丝, float 丞丘丞丒丅三三丞丅, bool 丑丙丏不丕下丂丕丈) { }

	public static Vector3 SpringDampen(ref Vector3 丏世丝丒丅丐丐丈不, float 丆丒七丈丅东且丛业, float 丐与丝世丙丆上丕丁) { }

	private void Start() { }

	public void StopMomentumForce() { }

	public void UpdatePosition() { }

	public override void UpdateScrollbars(bool 世丐丂丌丂丏丞七一) { }

	public void UpdateScrollbars() { }

	[CompilerGenerated]
	internal void 不丛下丆七丘丟丑万(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丐丕丌丕丐下东丅丟(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	private void 丘丆丙丙下下下丗业() { }

	private void 丛丑上丌且下丘丛丒() { }

	protected void 丛丒业丞丞丂丗丅丁(UIProgressBar 下丘丘上一不丄丞丁, float 不丆丘丏丛下丏丅丑, float 世世且七丘专七丅三, float 上与丕上丁丏丄丑与, float 丂丄且上业丛丕丗不, bool 与丏丅丗七丑丆丅丐) { }

}
