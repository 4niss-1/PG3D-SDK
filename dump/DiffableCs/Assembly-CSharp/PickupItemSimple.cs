//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItemSimple : MonoBehaviour, 丂丘东丈三丏专丈专
{
	public float SecondsBeforeRespawn; //Field offset: 0x28
	public bool PickupOnCollide; //Field offset: 0x2C
	public bool SentPickup; //Field offset: 0x2D

	public PickupItemSimple() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void OnTriggerEnter(Collider 丑丙与与万不世丈三) { }

	public void Pickup() { }

	[丝丝丙且上专专七丑]
	internal void PunPickupSimple(丑一业丂丛丁专丛万 丗丝专丄万丕丘丄丌) { }

	public void RespawnAfter() { }

}
