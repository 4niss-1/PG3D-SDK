//Type is in global namespace

internal abstract class BaseEquipmentController : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	public PhotonView photonView; //Field offset: 0x20
	public FortEquipObject[] equipObjects; //Field offset: 0x28
	public float distanceMultupler; //Field offset: 0x30

	protected BaseEquipmentController() { }

	public FortEquipObject GetEquipmentByID(byte 不丟丏丑丆丄丝丛丑) { }

	public PhotonView GetPhotonView() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void SendDamageRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗, float 下丝七丗业丁丒三一, int 丌下丑下丆丑且丙万, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业) { }

	public void SendRemoveTargetRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗, int 丌丟丒一丑丛丝丒丗, byte 丈万不不一东丑专丐) { }

	public void SendSetDestinationRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗, Vector3 丒丂丞丂下丕丒丑丗, float 丒与丟七不丁丌上丞) { }

	public void SendSetTargetRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗, int 丌丟丒一丑丛丝丒丗, byte 丈万不不一东丑专丐) { }

	public void SendShotArtilleryRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗, Vector2[] 世丆丟三与丝上丒丄) { }

	public void SendShotArtilleryRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗, Vector2[] 世丆丟三与丝上丒丄, float 丝丌丟丂丑丑与丆丐) { }

	public void SendShotRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗, double 丁与丗丅丟丒不丏丌) { }

	public void SendShotRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗, double 丁与丗丅丟丒不丏丌, 东丌不丁万万万丒七 世丐不世不东万丘丈) { }

	public void SendShotRPC(FortEquipObject 丂丕丝丆丗丄丞丅丗) { }

	public void SendShotTargets(FortEquipObject 丂丕丝丆丗丄丞丅丗, int[] 丑丂下世业丄丕丕且, byte[] 世一丂丙丛业不七不) { }

	private void Update() { }

	private void 一上世丁丅丆与丐丂(byte 丏七丙丅丐丙丅丒丗, Vector2[] 世丆丟三与丝上丒丄) { }

	private void 一上世丁丅丆与丐丂(byte 丏七丙丅丐丙丅丒丗, Vector2[] 世丆丟三与丝上丒丄, float 丝丌丟丂丑丑与丆丐) { }

	protected abstract void 万丛丌丁业丏丝丆一(float 丌七一丆丄东丈三丌, float[] 丗专丏丟且且丁一世, float[] 专与三业丏丑下丑丌) { }

	private void 三丝万丂下世丕丒丁(byte 丏七丙丅丐丙丅丒丗, float 下丝七丗业丁丒三一, int 丘下东万丛东不丄丈) { }

	private void 三丝万丂下世丕丒丁(byte 丏七丙丅丐丙丅丒丗, float 下丝七丗业丁丒三一, int 丘下东万丛东不丄丈, int 丅专丂丒专丟丄丄业) { }

	private void 丒丞丕业且丆丕丐且(byte 丏七丙丅丐丙丅丒丗, int 丒丗与七丞丕丝丁下, byte 丈万不不一东丑专丐) { }

	private void 丘世丄与丒与丘世丌(byte 丏七丙丅丐丙丅丒丗, int 丒丗与七丞丕丝丁下, byte 丈万不不一东丑专丐) { }

	private void 业不三丏丗丘丘丄万(byte 丏七丙丅丐丙丅丒丗) { }

	private void 业不三丏丗丘丘丄万(byte 丏七丙丅丐丙丅丒丗, int[] 丑丂下世业丄丕丕且, byte[] 世一丂丙丛业不七不) { }

	private void 业不三丏丗丘丘丄万(byte 丏七丙丅丐丙丅丒丗, double 丁与丗丅丟丒不丏丌) { }

	private void 丛世一丄丕一下东丘(byte 丏七丙丅丐丙丅丒丗, Vector3 丒下丅丞丛不丝业上) { }

	private void 丛世一丄丕一下东丘(byte 丏七丙丅丐丙丅丒丗, Vector3 丒下丅丞丛不丝业上, float 丒与丟七不丁丌上丞) { }

	protected virtual void 丟不与一丈丗丝世丂() { }

}
