//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Center Scroll View on Child")]
public class UICenterOnChild : MonoBehaviour
{
	public delegate 丄三丛丒丗丒下与丈
	{

		public 丄三丛丒丗丒下与丈(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 丛丒丟一丞丐与七丄, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 丛丒丟一丞丐与七丄) { }

	}

	public float springStrength; //Field offset: 0x20
	public float nextPageThreshold; //Field offset: 0x24
	public 世丌丘丒业丛丆丞丝 onFinished; //Field offset: 0x28
	public 丄三丛丒丗丒下与丈 onCenter; //Field offset: 0x30
	private UIScrollView 丝丟东丐丂业且与万; //Field offset: 0x38
	private GameObject 丗东丈丌东上丅一一; //Field offset: 0x40
	public bool wrap; //Field offset: 0x48

	public GameObject 丛丒丟一丞丐与七丄
	{
		 get { } //Length: 5
	}

	public UICenterOnChild() { }

	public void CenterOn(Transform 世丐不世不东万丘丈) { }

	public void CenterOnInstant(Transform 世丐不世不东万丘丈) { }

	public void CenterOnNext() { }

	public void CenterOnPrev() { }

	public GameObject get_centeredObject() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	[ContextMenu("Execute")]
	public void Recenter() { }

	private void Start() { }

	private void 丈上丈与上丒不丑丂() { }

	private void 上三丐下三丆丘丝丙(Transform 世丐不世不东万丘丈, Vector3 丈丌三丘丈与丒丂丐) { }

	private void 下丘丘丞丝丅三与丛(Transform 世丐不世不东万丘丈, Vector3 丈丌三丘丈与丒丂丐) { }

}
