//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItemSyncer : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	private const float 丌丄丝业世丒丝丘丄; //Field offset: 0x0
	public bool IsWaitingForPickupInit; //Field offset: 0x28

	public PickupItemSyncer() { }

	public void AskForPickupItemSpawnTimes() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void OnJoinedRoom() { }

	public void OnPhotonPlayerConnected(东丌不丁万万万丒七 且丑丁丂丟丞丈丙丟) { }

	[与专丁丙丑丕丑丞丗]
	internal void PickupItemInit(double 且丛业不丙丐东丆丛, float[] 七且业丏丈丌且丙一) { }

	[与专丁丙丑丕丑丞丗]
	internal void RequestForPickupItems(丆一三丑丞业专丈丒 丑且与一丙上三丟丗) { }

	[Obsolete("Use RequestForPickupItems(PhotonMessageInfo msgInfo) with corrected typing instead.")]
	[与专丁丙丑丕丑丞丗]
	internal void RequestForPickupTimes(丆一三丑丞业专丈丒 丑且与一丙上三丟丗) { }

	private void 东丈丂丈丞丑万丅上(东丌不丁万万万丒七 不丐丄丑丆丛丟不上) { }

}
