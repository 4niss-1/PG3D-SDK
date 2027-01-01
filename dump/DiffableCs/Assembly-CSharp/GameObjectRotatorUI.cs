//Type is in global namespace

public class GameObjectRotatorUI : MonoBehaviour
{
	public bool resetOnEnable; //Field offset: 0x20
	[Header("Self Rotate")]
	public bool selfRotate; //Field offset: 0x21
	public float selfRotateTimeOut; //Field offset: 0x24
	public float selfRotateSpeed; //Field offset: 0x28
	[Header("Reset By Time")]
	public bool resetByTime; //Field offset: 0x2C
	public float resetTimeOut; //Field offset: 0x30
	public float resetSpeed; //Field offset: 0x34
	public Transform objectToRotate; //Field offset: 0x38
	public Vector3 defaultRotation; //Field offset: 0x40
	private float 一且丄世丏丗万丐丗; //Field offset: 0x4C

	public GameObjectRotatorUI() { }

	private void OnDrag(Vector2 丝丛丑七丝丁丌三世) { }

	private void OnEnable() { }

	public void ResetRotation() { }

	private void Update() { }

	private void 上与下丐丙七不丏丕(Vector2 丝丛丑七丝丁丌三世) { }

}
