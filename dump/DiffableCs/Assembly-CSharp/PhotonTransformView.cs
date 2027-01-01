//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Transform View")]
[RequireComponent(typeof(PhotonView))]
public class PhotonTransformView : MonoBehaviour, 丘丁不丒丕丙上丁业
{
	[SerializeField]
	public PhotonTransformViewPositionModel m_PositionModel; //Field offset: 0x20
	[SerializeField]
	public PhotonTransformViewRotationModel m_RotationModel; //Field offset: 0x28
	[SerializeField]
	public PhotonTransformViewScaleModel m_ScaleModel; //Field offset: 0x30
	private 三丕丂丟与丞世上世 三丒且下且丈业丐丆; //Field offset: 0x38
	private 丌丕专丏三丙丄丛下 世丈丞丙业一丏专且; //Field offset: 0x40
	private 不丘与三丂业丟丌丕 不东丌丒丙三丅丐一; //Field offset: 0x48
	private PhotonView 专丌丐丟丄丁丘不与; //Field offset: 0x50
	private bool 下丛丄且与专丆丈丑; //Field offset: 0x58
	private bool 上丑丈七且世丟丆丙; //Field offset: 0x59
	private Transform 不上丅丛丒东丙丘万; //Field offset: 0x60

	private Transform 丄丕丈丂丅丟丄丈七
	{
		 get { } //Length: 124
	}

	public PhotonTransformView() { }

	private void Awake() { }

	private void OnEnable() { }

	public void OnPhotonSerializeView(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	public void SetSynchronizedValues(Vector3 三与丛业三上丝丐丑, float 丁一上下丐丕丏丅下) { }

	private void Update() { }

	private void 一下三且丗丒业下丌() { }

	private void 丌七丙丞东上世三丏() { }

	private void 丌万一业三专三丁丛() { }

	private void 不丅七与丘丂丙丞丑() { }

	private Transform 丛丞世丅丁丙丅与专() { }

}
