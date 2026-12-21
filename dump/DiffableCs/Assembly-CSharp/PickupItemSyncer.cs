//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItemSyncer : MonoBehaviour, 丂丘东丈三丏专丈专
{
	private const float 丙七丄丙世业七专且; //Field offset: 0x0
	public bool IsWaitingForPickupInit; //Field offset: 0x28

	public PickupItemSyncer() { }

	public void AskForPickupItemSpawnTimes() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void OnJoinedRoom() { }

	public void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 丌专丙一世七丙不丞) { }

	[丝丝丙且上专专七丑]
	internal void PickupItemInit(double 七下业下上与丕丐丑, Single[] 丙丆七世东丈丁丛丒) { }

	[丝丝丙且上专专七丑]
	internal void RequestForPickupItems(丑一业丂丛丁专丛万 丗丝专丄万丕丘丄丌) { }

	[Obsolete("Use RequestForPickupItems(PhotonMessageInfo msgInfo) with corrected typing instead.")]
	[丝丝丙且上专专七丑]
	internal void RequestForPickupTimes(丑一业丂丛丁专丛万 丗丝专丄万丕丘丄丌) { }

	private void 丛丛丂且业丘丈七专(万不丝丐丝丘丈且丌 丟丟专丑丗丈丞丐丛) { }

}
