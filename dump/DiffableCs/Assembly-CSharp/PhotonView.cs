//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon View")]
public class PhotonView : MonoBehaviour
{
	public int ownerId; //Field offset: 0x28
	public byte group; //Field offset: 0x2C
	protected internal bool 上业专专世丛丑丅丂; //Field offset: 0x2D
	public bool OwnerShipWasTransfered; //Field offset: 0x2E
	public int prefixBackup; //Field offset: 0x30
	internal object[] 丌万丙与丒不专一丐; //Field offset: 0x38
	protected internal object[] 专丟丟丆丈丌丟丂七; //Field offset: 0x40
	protected internal object[] 下丌丐丄丂丏三丈丘; //Field offset: 0x48
	public ViewSynchronization synchronization; //Field offset: 0x50
	public OnSerializeTransform onSerializeTransformOption; //Field offset: 0x54
	public OnSerializeRigidBody onSerializeRigidBodyOption; //Field offset: 0x58
	public OwnershipOption ownershipTransfer; //Field offset: 0x5C
	public List<Component> ObservedComponents; //Field offset: 0x60
	private Dictionary<Component, MethodInfo> 丞丒世业丟下业与世; //Field offset: 0x68
	[SerializeField]
	private int viewIdField; //Field offset: 0x70
	public int instantiationId; //Field offset: 0x74
	public int currentMasterID; //Field offset: 0x78
	protected internal bool 东一丒丝丛丕丑世丟; //Field offset: 0x7C
	[SerializeField]
	protected internal bool isRuntimeInstantiated; //Field offset: 0x7D
	protected internal bool 七丘不丌丏丞丂丑且; //Field offset: 0x7E
	internal 业丐丌专七丞丙丘丌[] 丏丛丌丆丘丙丈与丝; //Field offset: 0x80
	private MethodInfo 丐丅丙丟东丙且上七; //Field offset: 0x88
	private bool 丏丌丗不万丑丗三世; //Field offset: 0x90

	public bool 一东丐丈三丗丒业丙
	{
		 get { } //Length: 86
	}

	public int 丌丟丒一丑丛丝丒丗
	{
		 get { } //Length: 4
		 set { } //Length: 185
	}

	public bool 丏丁丐丑一丟丈世业
	{
		 get { } //Length: 147
	}

	public int 丐与丄一丟下丌丑丝
	{
		 get { } //Length: 81
	}

	public object[] 丒丄世下专丄丙三丑
	{
		 get { } //Length: 132
		 set { } //Length: 13
	}

	public 东丌不丁万万万丒七 丛丆丙丅丅丈丅三不
	{
		 get { } //Length: 10
	}

	public int 丛不丆丗丟丅丅丐七
	{
		 get { } //Length: 146
		 set { } //Length: 4
	}

	public int 丝丐丞丗丅丒丅业下
	{
		 get { } //Length: 4
	}

	public bool 丟丟丘丘专三丘一丁
	{
		 get { } //Length: 279
	}

	public PhotonView() { }

	protected internal void Awake() { }

	public void DeserializeView(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	public static PhotonView Find(int 丌丟丒一丑丛丝丒丗) { }

	public static PhotonView Get(GameObject 一丘丝不丟丕丑丐与) { }

	public static PhotonView Get(Component 业丕业业丙丄与丂丂) { }

	public int get_CreatorActorNr() { }

	public object[] get_instantiationData() { }

	public bool get_isMine() { }

	public bool get_isOwnerActive() { }

	public bool get_isSceneView() { }

	public 东丌不丁万万万丒七 get_owner() { }

	public int get_OwnerActorNr() { }

	public int get_prefix() { }

	public int get_viewID() { }

	protected internal void OnDestroy() { }

	public void OnMasterClientSwitched(东丌不丁万万万丒七 丕不丏丑东丐下丏丄) { }

	public void RefreshRpcMonoBehaviourCache() { }

	public void RequestOwnership() { }

	public void SerializeView(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	public void set_instantiationData(object[] 丁丗世下七丒丑丏丒) { }

	public void set_prefix(int 丁丗世下七丒丑丏丒) { }

	public void set_viewID(int 丁丗世下七丒丑丏丒) { }

	public override string ToString() { }

	public void TransferOwnership(int 丟与丈丞丂丕与丏丐) { }

	public void TransferOwnership(东丌不丁万万万丒七 丙丈丂下丆丙东上丙) { }

	protected internal void 丈丗丙丛丂三丞丛丈(Component 业丕业业丙丄与丂丂, 丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	internal void 丈且丁丌丙丏丂丐一(丒丒丈专丒丆丁与丐 丑丛丆丐万专业一丟, PhotonTargets 世丐不世不东万丘丈, bool 丂上万丟世世三丕丒, object[] 世与三丘丏丟上专业) { }

	internal void 丈且丁丌丙丏丂丐一(丒丒丈专丒丆丁与丐 丑丛丆丐万专业一丟, 东丌不丁万万万丒七 不丐丄丑丆丛丟不上, bool 丂上万丟世世三丕丒, object[] 世与三丘丏丟上专业) { }

	internal void 且丏业业丗丆丞三丛(丒丒丈专丒丆丁与丐 丑丛丆丐万专业一丟, PhotonTargets 世丐不世不东万丘丈, object[] 世与三丘丏丟上专业) { }

	internal void 且丏业业丗丆丞三丛(丒丒丈专丒丆丁与丐 丑丛丆丐万专业一丟, 东丌不丁万万万丒七 不丐丄丑丆丛丟不上, object[] 世与三丘丏丟上专业) { }

	protected internal void 丙丐不丈丈一万丕丆(Component 业丕业业丙丄与丂丂, 丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	protected internal void 丝丞丞丗丌丑丐丌丒(Component 业丕业业丙丄与丂丂, 丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

}
