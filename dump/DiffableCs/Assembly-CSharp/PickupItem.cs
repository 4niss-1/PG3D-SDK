//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItem : MonoBehaviour, 丘丁不丒丕丙上丁业, 业丐丌专七丞丙丘丌
{
	public static HashSet<PickupItem> DisabledPickupItems; //Field offset: 0x0
	public float SecondsBeforeRespawn; //Field offset: 0x28
	public bool PickupOnTrigger; //Field offset: 0x2C
	public bool PickupIsMine; //Field offset: 0x2D
	public MonoBehaviour OnPickedUpCall; //Field offset: 0x30
	public bool SentPickup; //Field offset: 0x38
	public double TimeOfRespawn; //Field offset: 0x40

	public int 丛上三丙丅丒丁丟丁
	{
		 get { } //Length: 29
	}

	private static PickupItem() { }

	public PickupItem() { }

	public void Drop() { }

	public void Drop(Vector3 不丘专丑丞万丒丈丞) { }

	public int get_ViewID() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void OnPhotonSerializeView(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	public void OnTriggerEnter(Collider 丆丘丒丘与丝丗丗万) { }

	public void Pickup() { }

	[与专丁丙丑丕丑丞丗]
	internal void PunPickup(丆一三丑丞业专丈丒 丑且与一丙上三丟丗) { }

	[与专丁丙丑丕丑丞丗]
	internal void PunRespawn(Vector3 一一丛与丝丝丅丞丏) { }

	[与专丁丙丑丕丑丞丗]
	internal void PunRespawn() { }

	internal void 三丑丆不丟与丅丄丙(float 一七专与丒七丄丝丕) { }

}
