//Type is in global namespace

internal sealed class NetworkInterpolatedTransform : MonoBehaviour
{
	[SerializeField]
	internal Player_move_c playerMovec; //Field offset: 0x20
	public bool isStartAngel; //Field offset: 0x28
	public Vector3 correctPlayerPos; //Field offset: 0x2C
	public Quaternion correctPlayerRot; //Field offset: 0x38
	private Transform 与且七丒上下丂丁七; //Field offset: 0x48

	public NetworkInterpolatedTransform() { }

	private void Awake() { }

	public void StartAngel() { }

}
