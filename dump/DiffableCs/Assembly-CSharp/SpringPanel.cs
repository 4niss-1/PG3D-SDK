//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Spring Panel")]
[RequireComponent(typeof(UIPanel))]
public class SpringPanel : MonoBehaviour
{
	public delegate 世丌丘丒业丛丆丞丝
	{

		public 世丌丘丒业丛丆丞丝(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public static SpringPanel current; //Field offset: 0x0
	public Vector3 target; //Field offset: 0x20
	public float strength; //Field offset: 0x2C
	public 世丌丘丒业丛丆丞丝 onFinished; //Field offset: 0x30
	protected UIPanel 丁丁丞下丈丁丝丕丒; //Field offset: 0x38
	protected Transform 丑上丁丞专丏下丘丝; //Field offset: 0x40
	protected UIScrollView 丟丞丙世与丒丒且丅; //Field offset: 0x48
	protected bool 丗丂与丘东丄七丅丞; //Field offset: 0x50
	public float lerpFactor; //Field offset: 0x54
	private Vector3 世丛丕丕万且丛丂下; //Field offset: 0x58

	public SpringPanel() { }

	public static SpringPanel Begin(GameObject 七丙丛丕丘七且丒不, Vector3 一一丛与丝丝丅丞丏, float 丝丌丟丂丑丑与丆丐) { }

	public static SpringPanel BeginExtended(GameObject 七丙丛丕丘七且丒不, Vector3 一一丛与丝丝丅丞丏, float 丝丌丟丂丑丑与丆丐) { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	protected virtual void 丗不一不丐丞丙下丟() { }

	protected Vector3 丙丆丒丞世专丙丅丈(Vector3 丑丗丛专东丐下专丐, Vector3 下丛丏且丒丕丄丒丕, float 丝丌丟丂丑丑与丆丐) { }

}
