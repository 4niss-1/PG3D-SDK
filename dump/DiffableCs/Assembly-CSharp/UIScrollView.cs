//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Scroll View")]
[ExecuteInEditMode]
[RequireComponent(typeof(UIPanel))]
public class UIScrollView : MonoBehaviour
{
	public enum 丄丆一丟丅东三丘与
	{
		Always = 0,
		OnlyIfNeeded = 1,
		WhenDragging = 2,
	}

	public enum 丌一丑丄与丈三丌世
	{
		Horizontal = 0,
		Vertical = 1,
		Unrestricted = 2,
		Custom = 3,
	}

	public enum 丐丗丙丅七专世上上
	{
		None = 0,
		Momentum = 1,
		MomentumAndSpring = 2,
	}

	public delegate 丒不丆丅丐三丅业与
	{

		public 丒不丆丅丐三丅业与(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public static 与丂一丂丄且下丂一<UIScrollView> list; //Field offset: 0x0
	[CompilerGenerated]
	private Action<bool> 丈世与丗丄丐丆一丙; //Field offset: 0x20
	internal Action<bool> 丌丟上丗且丝且丏且; //Field offset: 0x28
	public 丌一丑丄与丈三丌世 movement; //Field offset: 0x30
	public 丐丗丙丅七专世上上 dragEffect; //Field offset: 0x34
	public bool restrictWithinPanel; //Field offset: 0x38
	public bool disableDragIfFits; //Field offset: 0x39
	public bool smoothDragStart; //Field offset: 0x3A
	public bool iOSDragEmulation; //Field offset: 0x3B
	public float scrollWheelFactor; //Field offset: 0x3C
	public float momentumAmount; //Field offset: 0x40
	public float dampenStrength; //Field offset: 0x44
	public UIProgressBar horizontalScrollBar; //Field offset: 0x48
	public UIProgressBar verticalScrollBar; //Field offset: 0x50
	public 丄丆一丟丅东三丘与 showScrollBars; //Field offset: 0x58
	public Vector2 customMovement; //Field offset: 0x5C
	public 丞丄丝丈丒丆不万丙 contentPivot; //Field offset: 0x64
	public 丒不丆丅丐三丅业与 onDragStarted; //Field offset: 0x68
	public 丒不丆丅丐三丅业与 onDragFinished; //Field offset: 0x70
	public 丒不丆丅丐三丅业与 onMomentumMove; //Field offset: 0x78
	public 丒不丆丅丐三丅业与 onStoppedMoving; //Field offset: 0x80
	public 丒不丆丅丐三丅业与 ScrollbarUpdating; //Field offset: 0x88
	[HideInInspector]
	[SerializeField]
	private Vector3 scale; //Field offset: 0x90
	[HideInInspector]
	[SerializeField]
	private Vector2 relativePositionOnReset; //Field offset: 0x9C
	protected Transform 丑上丁丞专丏下丘丝; //Field offset: 0xA8
	protected UIPanel 丁丁丞下丈丁丝丕丒; //Field offset: 0xB0
	protected Plane 丆丐丌丟下丂三丕丙; //Field offset: 0xB8
	protected Vector3 丞丟专业万万丗丈不; //Field offset: 0xC8
	protected bool 且丁丂丗丌与丘丕丙; //Field offset: 0xD4
	protected Vector3 丁不一丆丗丁丝丐专; //Field offset: 0xD8
	protected float 不东世丂且上一世丗; //Field offset: 0xE4
	protected Bounds 三丞上丂东丐世七万; //Field offset: 0xE8
	protected bool 下且丁丁与丟丗丟东; //Field offset: 0x100
	protected bool 丝与丂业丛丕丐三与; //Field offset: 0x101
	protected bool 一丏东丞一丛丈万丟; //Field offset: 0x102
	protected int 丑丈业丗丅丞与不丗; //Field offset: 0x104
	protected Vector2 业东丘丅与丏三七一; //Field offset: 0x108
	protected bool 下丈七一丞三不万丙; //Field offset: 0x110
	public float moveRelativeValue; //Field offset: 0x114
	public bool constrained; //Field offset: 0x118
	public bool isExtended; //Field offset: 0x119
	[CompilerGenerated]
	private bool <丝丌丑世丏专七上三>k__BackingField; //Field offset: 0x11A
	private bool 一丐丟与丑三不下丂; //Field offset: 0x11B
	[HideInInspector]
	public UICenterOnChild centerOnChild; //Field offset: 0x120
	private float 世且与不东丕丟一且; //Field offset: 0x128

	internal event Action<bool> 丈世与丗丄丐丆一丙
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public bool 七丕业不丒丂且丑丘
	{
		 get { } //Length: 8
	}

	public virtual bool 丅与丗一丒丗且东丗
	{
		 get { } //Length: 132
	}

	public bool 丅世丛丗丂丟丁且丟
	{
		 get { } //Length: 39
	}

	public virtual bool 丐丐丗丟下丕丂东丌
	{
		 get { } //Length: 134
	}

	public virtual bool 专且丝七与业东丑丒
	{
		 get { } //Length: 565
	}

	public virtual bool 丗丁丁丌三下东东丒
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 991
	}

	public bool 丗且三丘丛下丑东丞
	{
		 get { } //Length: 39
	}

	public Vector3 世丆东世丌且世东专
	{
		 get { } //Length: 25
		 set { } //Length: 29
	}

	public virtual Bounds 世丑业丛丘不丆且丁
	{
		 get { } //Length: 147
	}

	public bool 丘丈丙东且丘丑丏丟
	{
		 get { } //Length: 20
	}

	public UIPanel 丘业丟丏丕丕丟丙与
	{
		 get { } //Length: 8
	}

	private static UIScrollView() { }

	public UIScrollView() { }

	private void Awake() { }

	public void DisableSpring() { }

	public void Drag() { }

	public virtual Bounds get_bounds() { }

	public bool get_canMoveHorizontally() { }

	public bool get_canMoveVertically() { }

	public Vector3 get_currentMomentum() { }

	[CompilerGenerated]
	public virtual bool get_disableMoving() { }

	public bool get_isDragging() { }

	public bool get_isPressed() { }

	public UIPanel get_panel() { }

	public virtual bool get_shouldMove() { }

	public virtual bool get_shouldMoveHorizontally() { }

	public virtual bool get_shouldMoveVertically() { }

	public void InvalidateBounds() { }

	private void LateUpdate() { }

	[ContextMenu("Log Bounds")]
	public virtual void LogBounds() { }

	[ContextMenu("Move Relative On Value")]
	public void Move() { }

	public void MoveAbsolute(Vector3 丏一丈丑丑万丒丂丞) { }

	public virtual void MoveRelative(Vector3 丙丒丛万丒专专丕专) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnPan(Vector2 丝丛丑七丝丁丌三世) { }

	public void OnScrollBar() { }

	public void Press(bool 丅丒上丆丈丂业不丘) { }

	[ContextMenu("Reset Clipping Position")]
	public void ResetPosition() { }

	[ContextMenu("Restrict")]
	public void Restrict() { }

	public bool RestrictWithinBounds(bool 丝七丐丄一丒丐下业) { }

	public bool RestrictWithinBounds(bool 丝七丐丄一丒丐下业, bool 东丗丞万丄丞丁丁丏, bool 下丈丘丝专东丑丝丁) { }

	public void Scroll(float 丝丛丑七丝丁丌三世) { }

	public void ScrollStick(Vector2 丝丛丑七丝丁丌三世) { }

	public void set_currentMomentum(Vector3 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public virtual void set_disableMoving(bool 丁丗世下七丒丑丏丒) { }

	public virtual void SetDragAmount(float 丈丘专丁丒万丄丒丝, float 专丝丌不丞丁丕上丂, bool 上七专东一丙丏下东) { }

	public static Vector3 SpringDampen(ref Vector3 丏丘丙丗丁丒丙丞丒, float 丝丌丟丂丑丑与丆丐, float 一丌丆丆不三丗丕三) { }

	private void Start() { }

	public void StopMomentumForce() { }

	public void UpdatePosition() { }

	public virtual void UpdateScrollbars(bool 丆与不丂东丁万丕丝) { }

	public void UpdateScrollbars() { }

	protected void 丅丕世一业东丞丞丗(UIProgressBar 业丞丒丌丗丈丐丆上, float 上不上丝丅丌丅七丈, float 丗丂不上东七业丙丒, float 丈丑与丅丆丗丄丑一, float 丄丈丘丁丐丌丏且专, bool 且七丛且与丂丂丁不) { }

	private void 下且丐七丗上七丛上() { }

	[CompilerGenerated]
	internal void 丌上丂丂丞丌丒丗丆(Action<bool> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丏三丁丏不丛不丏万(Action<bool> 丁丗世下七丒丑丏丒) { }

	private void 丞下丂丕丂丂世丒丌() { }

}
