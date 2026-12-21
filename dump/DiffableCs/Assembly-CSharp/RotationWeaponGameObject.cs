//Type is in global namespace

public class RotationWeaponGameObject : MonoBehaviour
{
	internal enum 专丙丙丁丟丂丗丆万 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public 专丙丙丁丟丂丗丆万 axis; //Field offset: 0x20
	public float min; //Field offset: 0x24
	public float max; //Field offset: 0x28
	[SerializeField]
	private FirstPersonControlSharp firstPersonControlToUpdateRotations; //Field offset: 0x30
	private Transform 不丘丘丏东丂东丅世; //Field offset: 0x38
	private Vector3 万与东业且三丐丆丟; //Field offset: 0x40
	private Quaternion 丘丛丒丙丘上丅丞不; //Field offset: 0x4C
	private Quaternion 丝丑丄与丏上丈丐下; //Field offset: 0x5C
	private float 丕丑丄东丒丅丛丞丝; //Field offset: 0x6C

	public RotationWeaponGameObject() { }

	private void LateUpdate() { }

	private void SetActiveFalse() { }

	private void Start() { }

}
