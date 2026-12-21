//Type is in global namespace

public class RPG_Animation : MonoBehaviour
{
	internal enum 三丂世不不丞丟万下 : int
	{
		None = 0,
		Forward = 1,
		Backward = 2,
		StrafeLeft = 3,
		StrafeRight = 4,
		StrafeForwardLeft = 5,
		StrafeForwardRight = 6,
		StrafeBackLeft = 7,
		StrafeBackRight = 8,
	}

	internal enum 与丅下东丏丆丘丏业 : int
	{
		Idle = 0,
		Walk = 1,
		WalkBack = 2,
		StrafeLeft = 3,
		StrafeRight = 4,
		Jump = 5,
	}

	public static RPG_Animation instance; //Field offset: 0x0
	public 三丂世不不丞丟万下 currentMoveDir; //Field offset: 0x20
	public 与丅下东丏丆丘丏业 currentState; //Field offset: 0x24

	public RPG_Animation() { }

	private void Awake() { }

	public void Jump() { }

	public void SetCurrentMoveDir(Vector3 且丑丞丞丞与丂丝与) { }

	public void SetCurrentState() { }

	public void StartAnimation() { }

	private void Update() { }

	private void Walk() { }

	private void 丁丂万下丙丗丟世丈() { }

	private void 丁丌丈丁丁不丟丐丛() { }

	private void 丄丂丏专一上专丟且() { }

	private void 丄丐丐丌丗丑丑丑丝() { }

	private void 万丂丕七东一丆丈丅() { }

	private void 丏丒丙业丂丘丅丏丐() { }

	private void 丏丙丏丘万三且专丟() { }

	private void 丑丙下丟一丒丁丏上() { }

}
