//Type is in global namespace

public class RotationWeaponGameObject : MonoBehaviour
{
	public enum 丒丆丂丌七世丛七丗
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public 丒丆丂丌七世丛七丗 axis; //Field offset: 0x20
	public float min; //Field offset: 0x24
	public float max; //Field offset: 0x28
	[SerializeField]
	private FirstPersonControlSharp firstPersonControlToUpdateRotations; //Field offset: 0x30
	private Transform 一丂七丘丘丟丅丛下; //Field offset: 0x38
	private Vector3 丝丆丈丅丏丟一丙丙; //Field offset: 0x40
	private Quaternion 丙一丈不一丌下丆丆; //Field offset: 0x4C
	private Quaternion 一七丗丗与丈丐丐不; //Field offset: 0x5C
	private float 三丄万丑丘丘丕丘丟; //Field offset: 0x6C

	public RotationWeaponGameObject() { }

	private void LateUpdate() { }

	private void SetActiveFalse() { }

	private void Start() { }

}
