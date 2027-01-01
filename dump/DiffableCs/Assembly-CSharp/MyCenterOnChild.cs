//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/My Center Scroll View on Child")]
public class MyCenterOnChild : MonoBehaviour
{
	[CompilerGenerated]
	private Action<GameObject> 丄不万下丒丂业丂专; //Field offset: 0x20
	public bool endlessScroll; //Field offset: 0x28
	private GameObject 丗东丈丌东上丅一一; //Field offset: 0x30
	private UIScrollView 丝丟东丐丂业且与万; //Field offset: 0x38
	public float nextPageThreshold; //Field offset: 0x40
	public 世丌丘丒业丛丆丞丝 onFinished; //Field offset: 0x48
	public 丄三丛丒丗丒下与丈 onCenter; //Field offset: 0x50
	public float springStrength; //Field offset: 0x58

	internal event Action<GameObject> 丄不万下丒丂业丂专
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public GameObject 丛丒丟一丞丐与七丄
	{
		 get { } //Length: 5
	}

	public MyCenterOnChild() { }

	public bool CanCenterOnNext() { }

	public bool CanCenterOnPrev() { }

	public void CenterOn(Transform 世丐不世不东万丘丈) { }

	public void CenterOnInstant(Transform 世丐不世不东万丘丈) { }

	public void CenterOnNext() { }

	public void CenterOnPrev() { }

	public GameObject get_centeredObject() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void Recenter(bool 丝七丐丄一丒丐下业 = false) { }

	private void 丈上丈与上丒不丑丂() { }

	private void 上三丐下三丆丘丝丙(Transform 世丐不世不东万丘丈, Vector3 丈丌三丘丈与丒丂丐) { }

	private void 下丘丘丞丝丅三与丛(Transform 世丐不世不东万丘丈, Vector3 丈丌三丘丈与丒丂丐) { }

	[CompilerGenerated]
	internal void 业丟丛丆不丕丂丈且(Action<GameObject> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丛与丗七丘丄丘丐丕(Action<GameObject> 丁丗世下七丒丑丏丒) { }

}
