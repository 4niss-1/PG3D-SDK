//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Progress Bar")]
[ExecuteInEditMode]
public class UIProgressBar : UIWidgetContainer
{
	public delegate 丈上丈与上丒不丑丂
	{

		public 丈上丈与上丒不丑丂(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public enum 与丂业东下丏丄东一
	{
		LeftToRight = 0,
		RightToLeft = 1,
		BottomToTop = 2,
		TopToBottom = 3,
	}

	public static UIProgressBar current; //Field offset: 0x0
	public 丈上丈与上丒不丑丂 onDragFinished; //Field offset: 0x20
	public Transform thumb; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	protected UIWidget mBG; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	protected UIWidget mFG; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	protected float mValue; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	protected 与丂业东下丏丄东一 mFill; //Field offset: 0x44
	protected Transform 丑上丁丞专丏下丘丝; //Field offset: 0x48
	protected bool 丒丗一七丆丂丏丐丄; //Field offset: 0x50
	protected Camera 专丂丕丕丁专一上东; //Field offset: 0x58
	protected float 不丑丌丂丘丕且丝丒; //Field offset: 0x60
	public int numberOfSteps; //Field offset: 0x64
	public List<EventDelegate> onChange; //Field offset: 0x68

	public UIWidget 一丞丛业三七丄丂上
	{
		 get { } //Length: 5
		 set { } //Length: 128
	}

	public float 丁上丈丛丌丄专丏丆
	{
		 get { } //Length: 194
		 set { } //Length: 1283
	}

	public float 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 70
		 set { } //Length: 472
	}

	public UIWidget 万且丁上上不丛东丆
	{
		 get { } //Length: 5
		 set { } //Length: 128
	}

	public Transform 与上丏与下丛不东下
	{
		 get { } //Length: 124
	}

	public Camera 丗丛丕丁丅丞丐一业
	{
		 get { } //Length: 188
	}

	protected bool 丙丗七业上丝丌丞七
	{
		 get { } //Length: 17
	}

	public 与丂业东下丏丄东一 东世三丄世一下丙丞
	{
		 get { } //Length: 4
		 set { } //Length: 29
	}

	protected bool 丞丞且丆丘丙丙丘丛
	{
		 get { } //Length: 17
	}

	public UIProgressBar() { }

	public virtual void ForceUpdate() { }

	public float get_alpha() { }

	public UIWidget get_backgroundWidget() { }

	public Camera get_cachedCamera() { }

	public Transform get_cachedTransform() { }

	public 与丂业东下丏丄东一 get_fillDirection() { }

	public UIWidget get_foregroundWidget() { }

	public float get_value() { }

	public virtual void OnPan(Vector2 丝丛丑七丝丁丌三世) { }

	protected void OnValidate() { }

	public void set_alpha(float 丁丗世下七丒丑丏丒) { }

	public void set_backgroundWidget(UIWidget 丁丗世下七丒丑丏丒) { }

	public void set_fillDirection(与丂业东下丏丄东一 丁丗世下七丒丑丏丒) { }

	public void set_foregroundWidget(UIWidget 丁丗世下七丒丑丏丒) { }

	public void set_value(float 丁丗世下七丒丑丏丒) { }

	protected void Start() { }

	protected void Update() { }

	protected virtual float 丂上万丟与一世且万(Vector2 丟丄丈丑丐丈东丒世) { }

	protected virtual void 丈下不丁丘丅丁丏丟() { }

	protected void 三丘下丞丛上一一与(Vector3 丕丟丌丑一丄丕东丙) { }

	protected bool 丐业一丞丕丆业丝丒() { }

	protected float 世丄东世世丕丞丌丞(Vector2 世七上丞与丁不七世) { }

	protected bool 丟不丒丁丐丌丏丂丂() { }

	protected virtual void 丟专丙丅不丝与丗与() { }

}
