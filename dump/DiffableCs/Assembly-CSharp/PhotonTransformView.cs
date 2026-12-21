//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Transform View")]
[RequireComponent(typeof(PhotonView))]
public class PhotonTransformView : MonoBehaviour, 世且丁丂丝丑丏丐丝
{
	[SerializeField]
	public PhotonTransformViewPositionModel m_PositionModel; //Field offset: 0x20
	[SerializeField]
	public PhotonTransformViewRotationModel m_RotationModel; //Field offset: 0x28
	[SerializeField]
	public PhotonTransformViewScaleModel m_ScaleModel; //Field offset: 0x30
	private 东三丟与且丛丗丙丝 下丆三丛七丐丑丁丅; //Field offset: 0x38
	private 丙丆丞且与丄下丂万 上丞三丕丈丁不丞业; //Field offset: 0x40
	private 上丘专三丌七且下丕 丛丝三一丞丅万业世; //Field offset: 0x48
	private PhotonView 东上丂丏下丘下业丏; //Field offset: 0x50
	private bool 丁业丄丅丏丛丙世丒; //Field offset: 0x58
	private bool 丌丁专三丏丂丏业世; //Field offset: 0x59
	private Transform 世丙一丑丐上上下丑; //Field offset: 0x60

	private Transform 丆丈丟下丏丗下丟下
	{
		private get { } //Length: 124
	}

	public PhotonTransformView() { }

	private void Awake() { }

	private void OnEnable() { }

	public override void OnPhotonSerializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	public void SetSynchronizedValues(Vector3 万丐丙丝下丛丁丛业, float 丐丝业上丐下七世丅) { }

	private void Update() { }

	private void 丆丐丒丙丌不丅丄不() { }

	private void 丌下丒七专丈世丒业() { }

	private void 不丈丝丕丁一专且丘() { }

	private Transform 专丐丈七丅丌且丆丂() { }

	private void 丘丏与一下丄丛与丛() { }

}
