//Type is in global namespace

public class RPG_Animation : MonoBehaviour
{
	public enum 丂不且万丁丝七且丈
	{
		Idle = 0,
		Walk = 1,
		WalkBack = 2,
		StrafeLeft = 3,
		StrafeRight = 4,
		Jump = 5,
	}

	public enum 世丈七不丞与丌丄丑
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

	public static RPG_Animation instance; //Field offset: 0x0
	public 世丈七不丞与丌丄丑 currentMoveDir; //Field offset: 0x20
	public 丂不且万丁丝七且丈 currentState; //Field offset: 0x24

	public RPG_Animation() { }

	private void Awake() { }

	public void Jump() { }

	public void SetCurrentMoveDir(Vector3 丏丒丝上丒上丝丂丄) { }

	public void SetCurrentState() { }

	public void StartAnimation() { }

	private void Update() { }

	private void Walk() { }

	private void 丂业上专不丕专丟下() { }

	private void 丅东七丌丗丞下丘世() { }

	private void 下一七与丗东下丑不() { }

	private void 丑世七丈丕上三丛丏() { }

	private void 且与丌丗且丂丂丌七() { }

	private void 丕一且丂丅丒丄世丄() { }

	private void 丕丛业且不一丘丆丏() { }

	private void 丞与丂专东东下丘丂() { }

}
