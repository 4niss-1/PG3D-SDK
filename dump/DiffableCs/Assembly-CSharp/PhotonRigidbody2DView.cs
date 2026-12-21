//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Rigidbody 2D View")]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PhotonView))]
public class PhotonRigidbody2DView : MonoBehaviour, 世且丁丂丝丑丏丐丝
{
	[SerializeField]
	private bool m_SynchronizeVelocity; //Field offset: 0x20
	[SerializeField]
	private bool m_SynchronizeAngularVelocity; //Field offset: 0x21
	private Rigidbody2D 丂丙三丒且且东丛丞; //Field offset: 0x28

	public PhotonRigidbody2DView() { }

	private void Awake() { }

	public override void OnPhotonSerializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

}
