//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItemSimple : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	public float SecondsBeforeRespawn; //Field offset: 0x28
	public bool PickupOnCollide; //Field offset: 0x2C
	public bool SentPickup; //Field offset: 0x2D

	public PickupItemSimple() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void OnTriggerEnter(Collider 丆丘丒丘与丝丗丗万) { }

	public void Pickup() { }

	[与专丁丙丑丕丑丞丗]
	internal void PunPickupSimple(丆一三丑丞业专丈丒 丑且与一丙上三丟丗) { }

	public void RespawnAfter() { }

}
