//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Progress Bar")]
[ExecuteInEditMode]
public class UIProgressBar : UIWidgetContainer
{
	internal sealed class 丄丆东业东业丑七丕 : MulticastDelegate
	{

		public 丄丆东业东业丑七丕(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	internal enum 丘一丆世东丝丏万世 : int
	{
		LeftToRight = 0,
		RightToLeft = 1,
		BottomToTop = 2,
		TopToBottom = 3,
	}

	public static UIProgressBar current; //Field offset: 0x0
	public 丄丆东业东业丑七丕 onDragFinished; //Field offset: 0x20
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
	protected 丘一丆世东丝丏万世 mFill; //Field offset: 0x44
	protected Transform 业专丑万丘丂丑世七; //Field offset: 0x48
	protected bool 万丘丞丗专世与丌丆; //Field offset: 0x50
	protected Camera 丅业丂不丄丌丐丞三; //Field offset: 0x58
	protected float 丗不丈丟丒与三下丙; //Field offset: 0x60
	public int numberOfSteps; //Field offset: 0x64
	public List<EventDelegate> onChange; //Field offset: 0x68

	public UIWidget 一丙下七丟上丞丗万
	{
		 get { } //Length: 5
		 set { } //Length: 128
	}

	protected bool 丂丄丐丝丒丁丑丅丄
	{
		 get { } //Length: 17
	}

	public UIWidget 丄万丐专丞与万丑且
	{
		 get { } //Length: 5
		 set { } //Length: 128
	}

	public float 丌丌丏丁一下丕丑业
	{
		 get { } //Length: 194
		 set { } //Length: 1283
	}

	public float 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 70
		 set { } //Length: 472
	}

	public 丘一丆世东丝丏万世 专七丝丝丞万丐丏丝
	{
		 get { } //Length: 4
		 set { } //Length: 29
	}

	public Camera 丘且丂万上丞丂丕丟
	{
		 get { } //Length: 188
	}

	protected bool 丙丛丕丐丑丄丘世一
	{
		 get { } //Length: 17
	}

	public Transform 东丙七丁一丟丗世丑
	{
		 get { } //Length: 124
	}

	public UIProgressBar() { }

	public override void ForceUpdate() { }

	public float get_alpha() { }

	public UIWidget get_backgroundWidget() { }

	public Camera get_cachedCamera() { }

	public Transform get_cachedTransform() { }

	public 丘一丆世东丝丏万世 get_fillDirection() { }

	public UIWidget get_foregroundWidget() { }

	public float get_value() { }

	public override void OnPan(Vector2 世丙丅丙业丛七丆上) { }

	protected void OnValidate() { }

	public void set_alpha(float 丒丂丐丘丂三丅丐丕) { }

	public void set_backgroundWidget(UIWidget 丒丂丐丘丂三丅丐丕) { }

	public void set_fillDirection(丘一丆世东丝丏万世 丒丂丐丘丂三丅丐丕) { }

	public void set_foregroundWidget(UIWidget 丒丂丐丘丂三丅丐丕) { }

	public void set_value(float 丒丂丐丘丂三丅丐丕) { }

	protected void Start() { }

	protected void Update() { }

	protected override float 丅下丕丟丏丌下丂丌(Vector2 丞丟一丞丘与丒丐丙) { }

	protected bool 丆丙不丆丄丟丐丂丆() { }

	protected float 丐丝东丗丕专丗丕丙(Vector2 与七丕丄丆丁丈丁丙) { }

	protected bool 丑丐丌东丐丌丈与专() { }

	protected void 丙三丝世丑丈丅丟一(Vector3 丘丈下万丕丌丌丌丘) { }

	protected override void 东专丏且万丛丄丘丌() { }

	protected override void 东丗一丑丒丘丟丞丌() { }

}
