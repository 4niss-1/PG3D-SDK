//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/My Center Scroll View on Child")]
public class MyCenterOnChild : MonoBehaviour
{
	[CompilerGenerated]
	private Action<GameObject> 丑丆丟丛下业丟丁丂; //Field offset: 0x20
	public bool endlessScroll; //Field offset: 0x28
	private GameObject 丅世丏丗业丐丁且一; //Field offset: 0x30
	private UIScrollView 丞丞万丟万丘丝万不; //Field offset: 0x38
	public float nextPageThreshold; //Field offset: 0x40
	public 丞丟三东丅丛下上丒 onFinished; //Field offset: 0x48
	public 下丏业业业且丕丝丗 onCenter; //Field offset: 0x50
	public float springStrength; //Field offset: 0x58

	internal event Action<GameObject> 丑丆丟丛下业丟丁丂
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public GameObject 丕丆丌丝丄专丛丆丙
	{
		 get { } //Length: 5
	}

	public MyCenterOnChild() { }

	public bool CanCenterOnNext() { }

	public bool CanCenterOnPrev() { }

	public void CenterOn(Transform 丗丛与丝丂丟业上丗) { }

	public void CenterOnInstant(Transform 丗丛与丝丂丟业上丗) { }

	public void CenterOnNext() { }

	public void CenterOnPrev() { }

	public GameObject get_centeredObject() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void Recenter(bool 丈丏一丒丑丈丄东丗 = false) { }

	private void 丄丆东业东业丑七丕() { }

	[CompilerGenerated]
	internal void 不一丟丐世下丄三丑(Action<GameObject> 丒丂丐丘丂三丅丐丕) { }

	private void 丗丄丐丄丐上万丂专(Transform 丗丛与丝丂丟业上丗, Vector3 丈丒丌一上丘与丟不) { }

	[CompilerGenerated]
	internal void 丘东丘丅丄丅丌七丄(Action<GameObject> 丒丂丐丘丂三丅丐丕) { }

	private void 丛业丝丗丄丁丂丄丐(Transform 丗丛与丝丂丟业上丗, Vector3 丈丒丌一上丘与丟不) { }

}
