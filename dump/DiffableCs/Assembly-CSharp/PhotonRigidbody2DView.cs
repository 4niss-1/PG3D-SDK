//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Rigidbody 2D View")]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PhotonView))]
public class PhotonRigidbody2DView : MonoBehaviour, 丘丁不丒丕丙上丁业
{
	[SerializeField]
	private bool m_SynchronizeVelocity; //Field offset: 0x20
	[SerializeField]
	private bool m_SynchronizeAngularVelocity; //Field offset: 0x21
	private Rigidbody2D 丌专丒业丒万丐丝丄; //Field offset: 0x28

	public PhotonRigidbody2DView() { }

	private void Awake() { }

	public void OnPhotonSerializeView(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

}
