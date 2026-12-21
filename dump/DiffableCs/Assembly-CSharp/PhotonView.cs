//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon View")]
public class PhotonView : MonoBehaviour
{
	public int ownerId; //Field offset: 0x28
	public byte group; //Field offset: 0x2C
	protected private bool 丈三东丝一丘东丌丈; //Field offset: 0x2D
	public bool OwnerShipWasTransfered; //Field offset: 0x2E
	public int prefixBackup; //Field offset: 0x30
	internal Object[] 丒下世丂万丈丆丞丒; //Field offset: 0x38
	protected private Object[] 东三业丌丈丌丁一下; //Field offset: 0x40
	protected private Object[] 专丘丈丕七丂丆丏丟; //Field offset: 0x48
	public ViewSynchronization synchronization; //Field offset: 0x50
	public OnSerializeTransform onSerializeTransformOption; //Field offset: 0x54
	public OnSerializeRigidBody onSerializeRigidBodyOption; //Field offset: 0x58
	public OwnershipOption ownershipTransfer; //Field offset: 0x5C
	public List<Component> ObservedComponents; //Field offset: 0x60
	private Dictionary<Component, MethodInfo> 世丝七东丞东不与下; //Field offset: 0x68
	[SerializeField]
	private int viewIdField; //Field offset: 0x70
	public int instantiationId; //Field offset: 0x74
	public int currentMasterID; //Field offset: 0x78
	protected private bool 上七丂丁丌丒丟世且; //Field offset: 0x7C
	[SerializeField]
	protected private bool isRuntimeInstantiated; //Field offset: 0x7D
	protected private bool 万一丛东丙世三丗专; //Field offset: 0x7E
	internal 丂丘东丈三丏专丈专[] 丅专丈万不万丝丆丝; //Field offset: 0x80
	private MethodInfo 丟丅且世丕丐丟丌上; //Field offset: 0x88
	private bool 丏丁丘专丏丐三丞七; //Field offset: 0x90

	public Object[] 丅一不丏丒丞丒一七
	{
		 get { } //Length: 132
		 set { } //Length: 13
	}

	public int 不下丑丘丟丐丈一丘
	{
		 get { } //Length: 81
	}

	public int 丑丂丁七不丛丙丙丑
	{
		 get { } //Length: 4
		 set { } //Length: 185
	}

	public bool 专丗丆丈丏三丆丝丏
	{
		 get { } //Length: 279
	}

	public bool 丗丙丌七与七丁丒上
	{
		 get { } //Length: 86
	}

	public 万不丝丐丝丘丈且丌 业不丈丒丏上丌丏业
	{
		 get { } //Length: 10
	}

	public int 丛丕丕丄丄专丑丗丂
	{
		 get { } //Length: 146
		 set { } //Length: 4
	}

	public int 东丙丙丁不与下丞丑
	{
		 get { } //Length: 4
	}

	public bool 丟丆丘丘丌丁专丒丌
	{
		 get { } //Length: 147
	}

	public PhotonView() { }

	protected private void Awake() { }

	public void DeserializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	public static PhotonView Find(int 丑丂丁七不丛丙丙丑) { }

	public static PhotonView Get(GameObject 丏丌丝丏万一丁丟东) { }

	public static PhotonView Get(Component 且丄下世业丄丂丛丐) { }

	public int get_CreatorActorNr() { }

	public Object[] get_instantiationData() { }

	public bool get_isMine() { }

	public bool get_isOwnerActive() { }

	public bool get_isSceneView() { }

	public 万不丝丐丝丘丈且丌 get_owner() { }

	public int get_OwnerActorNr() { }

	public int get_prefix() { }

	public int get_viewID() { }

	protected private void OnDestroy() { }

	public void OnMasterClientSwitched(万不丝丐丝丘丈且丌 丄万不丅世东下丅世) { }

	public void RefreshRpcMonoBehaviourCache() { }

	public void RequestOwnership() { }

	public void SerializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	public void set_instantiationData(Object[] 丒丂丐丘丂三丅丐丕) { }

	public void set_prefix(int 丒丂丐丘丂三丅丐丕) { }

	public void set_viewID(int 丒丂丐丘丂三丅丐丕) { }

	public virtual string ToString() { }

	public void TransferOwnership(int 业丟丘丒万丈一丂三) { }

	public void TransferOwnership(万不丝丐丝丘丈且丌 丐丗不丆业丒上丞丛) { }

	protected private void 一丅丅丛丛丘丂丗三(Component 且丄下世业丄丂丛丐, 丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	protected private void 丂东丄东丞下丑丙丐(Component 且丄下世业丄丂丛丐, 丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	internal void 丆专丑丛丗上丌丒与(与丞七不丑丌丕丘丂 丈上丁丛不丘丅丈七, PhotonTargets 丗丛与丝丂丟业上丗, Object[] 七丅专丝丞丐丂东丌) { }

	internal void 丆专丑丛丗上丌丒与(与丞七不丑丌丕丘丂 丈上丁丛不丘丅丈七, 万不丝丐丝丘丈且丌 丟丟专丑丗丈丞丐丛, Object[] 七丅专丝丞丐丂东丌) { }

	protected private void 万丌万丒丘丌与丏丆(Component 且丄下世业丄丂丛丐, 丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	internal void 丛丘且世且丒丘丘丁(与丞七不丑丌丕丘丂 丈上丁丛不丘丅丈七, PhotonTargets 丗丛与丝丂丟业上丗, bool 丙且一专丏上丘丗丒, Object[] 七丅专丝丞丐丂东丌) { }

	internal void 丛丘且世且丒丘丘丁(与丞七不丑丌丕丘丂 丈上丁丛不丘丅丈七, 万不丝丐丝丘丈且丌 丟丟专丑丗丈丞丐丛, bool 丙且一专丏上丘丗丒, Object[] 七丅专丝丞丐丂东丌) { }

}
