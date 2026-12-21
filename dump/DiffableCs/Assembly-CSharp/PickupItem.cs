//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItem : MonoBehaviour, 世且丁丂丝丑丏丐丝, 丂丘东丈三丏专丈专
{
	public static HashSet<PickupItem> DisabledPickupItems; //Field offset: 0x0
	public float SecondsBeforeRespawn; //Field offset: 0x28
	public bool PickupOnTrigger; //Field offset: 0x2C
	public bool PickupIsMine; //Field offset: 0x2D
	public MonoBehaviour OnPickedUpCall; //Field offset: 0x30
	public bool SentPickup; //Field offset: 0x38
	public double TimeOfRespawn; //Field offset: 0x40

	public int 丏丘丝丈丘且且丞专
	{
		 get { } //Length: 29
	}

	private static PickupItem() { }

	public PickupItem() { }

	public void Drop() { }

	public void Drop(Vector3 丕万业丏丄丑丐下丛) { }

	public int get_ViewID() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public override void OnPhotonSerializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	public void OnTriggerEnter(Collider 丑丙与与万不世丈三) { }

	public void Pickup() { }

	[丝丝丙且上专专七丑]
	internal void PunPickup(丑一业丂丛丁专丛万 丗丝专丄万丕丘丄丌) { }

	[丝丝丙且上专专七丑]
	internal void PunRespawn(Vector3 丈万一丗丕专丌丌丑) { }

	[丝丝丙且上专专七丑]
	internal void PunRespawn() { }

	internal void 丌丏世丙世丞七丐丆(float 世丘丛丌丗东丟丕丝) { }

}
