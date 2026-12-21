//Type is in global namespace

internal abstract class SubscribeOnTriggerObject : MonoBehaviour
{
	[SerializeField]
	private TriggerObject _triggerObject; //Field offset: 0x20
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x28

	internal PhotonView 且丏世丕丕丅东世一
	{
		internal get { } //Length: 141
	}

	protected SubscribeOnTriggerObject() { }

	private void Awake() { }

	private void OnDestroy() { }

	protected abstract void 万丙丌丂丄下丁丘与(int 丌丄丝万业世丅丛且) { }

	internal PhotonView 丒东丌丗丙丐丛世丈() { }

	internal void 丟丂东丒万万下丛丘(PhotonView 丙一丝丑下丑丞丈与) { }

}
