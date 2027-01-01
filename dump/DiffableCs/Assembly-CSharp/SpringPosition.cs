//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : MonoBehaviour
{
	public delegate 世丌丘丒业丛丆丞丝
	{

		public 世丌丘丒业丛丆丞丝(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public static SpringPosition current; //Field offset: 0x0
	public Vector3 target; //Field offset: 0x20
	public float strength; //Field offset: 0x2C
	public bool worldSpace; //Field offset: 0x30
	public bool ignoreTimeScale; //Field offset: 0x31
	public bool updateScrollView; //Field offset: 0x32
	public 世丌丘丒业丛丆丞丝 onFinished; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	public string callWhenFinished; //Field offset: 0x48
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x50
	private float 七七丈丕丐丞丅丑世; //Field offset: 0x58
	private UIScrollView 丏且丄不丅业丛业丅; //Field offset: 0x60

	public SpringPosition() { }

	public static SpringPosition Begin(GameObject 七丙丛丕丘七且丒不, Vector3 一一丛与丝丝丅丞丏, float 丝丌丟丂丑丑与丆丐) { }

	private void Start() { }

	private void Update() { }

	private void 下七丌专丑丒一万专() { }

}
