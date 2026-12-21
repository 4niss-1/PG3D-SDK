//Type is in global namespace

internal abstract class BaseEquipmentController : MonoBehaviour, 丂丘东丈三丏专丈专
{
	public PhotonView photonView; //Field offset: 0x20
	public FortEquipObject[] equipObjects; //Field offset: 0x28
	public float distanceMultupler; //Field offset: 0x30

	protected BaseEquipmentController() { }

	public FortEquipObject GetEquipmentByID(byte 丅丐丝与一丌丛丑丒) { }

	public PhotonView GetPhotonView() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void SendDamageRPC(FortEquipObject 丌东丞丟丙丗丙丙世, float 丟丄丒万专丙且丄丙, int 丞丛世世丏丗丙上不, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛) { }

	public void SendRemoveTargetRPC(FortEquipObject 丌东丞丟丙丗丙丙世, int 丑丂丁七不丛丙丙丑, byte 专丕丏业丆不七丌丒) { }

	public void SendSetDestinationRPC(FortEquipObject 丌东丞丟丙丗丙丙世, Vector3 不丞丌七丛世丞丅丅, float 丘丝下上七与丈丝七) { }

	public void SendSetTargetRPC(FortEquipObject 丌东丞丟丙丗丙丙世, int 丑丂丁七不丛丙丙丑, byte 专丕丏业丆不七丌丒) { }

	public void SendShotArtilleryRPC(FortEquipObject 丌东丞丟丙丗丙丙世, Vector2[] 丗专丁丙丛丙丝丗丂) { }

	public void SendShotArtilleryRPC(FortEquipObject 丌东丞丟丙丗丙丙世, Vector2[] 丗专丁丙丛丙丝丗丂, float 丆丒七丈丅东且丛业) { }

	public void SendShotRPC(FortEquipObject 丌东丞丟丙丗丙丙世, double 万丌且且东业丅且丏) { }

	public void SendShotRPC(FortEquipObject 丌东丞丟丙丗丙丙世, double 万丌且且东业丅且丏, 万不丝丐丝丘丈且丌 丗丛与丝丂丟业上丗) { }

	public void SendShotRPC(FortEquipObject 丌东丞丟丙丗丙丙世) { }

	public void SendShotTargets(FortEquipObject 丌东丞丟丙丗丙丙世, Int32[] 七业丏丅丁下丐万世, Byte[] 丁丒丛且丞下丑丅丂) { }

	private void Update() { }

	private void 丅丏丈丅丅丂万丒丁(byte 世三世丛丌丛丒丝丕, Vector3 不丌万丙世丁丞丁丄) { }

	private void 丅丏丈丅丅丂万丒丁(byte 世三世丛丌丛丒丝丕, Vector3 不丌万丙世丁丞丁丄, float 丘丝下上七与丈丝七) { }

	private void 上丕丕三丈丌与七丄(byte 世三世丛丌丛丒丝丕) { }

	private void 上丕丕三丈丌与七丄(byte 世三世丛丌丛丒丝丕, Int32[] 七业丏丅丁下丐万世, Byte[] 丁丒丛且丞下丑丅丂) { }

	private void 上丕丕三丈丌与七丄(byte 世三世丛丌丛丒丝丕, double 万丌且且东业丅且丏) { }

	protected override void 下丅东丄丌丐不丈丕() { }

	protected abstract void 丌丗丐丂丁业专丘丗(float 丌丄丏且丛丝且丞丑, Single[] 丁丝专东丗一丈七三, Single[] 专丏丌丝三丟丆丌不) { }

	private void 丏丆万世三丟丟业丆(byte 世三世丛丌丛丒丝丕, Vector2[] 丗专丁丙丛丙丝丗丂) { }

	private void 丏丆万世三丟丟业丆(byte 世三世丛丌丛丒丝丕, Vector2[] 丗专丁丙丛丙丝丗丂, float 丆丒七丈丅东且丛业) { }

	private void 丏丝丌三丟东丘且七(byte 世三世丛丌丛丒丝丕, int 世下专上丁丂丘三丌, byte 专丕丏业丆不七丌丒) { }

	private void 丝丌丞丄丘丒丂丒丛(byte 世三世丛丌丛丒丝丕, int 世下专上丁丂丘三丌, byte 专丕丏业丆不七丌丒) { }

	private void 丞丞丈专东丈丝丕上(byte 世三世丛丌丛丒丝丕, float 丟丄丒万专丙且丄丙, int 三丈丈丌丑万丑丑下) { }

	private void 丞丞丈专东丈丝丕上(byte 世三世丛丌丛丒丝丕, float 丟丄丒万专丙且丄丙, int 三丈丈丌丑万丑丑下, int 丁丏丒业丘丈丛世丛) { }

}
