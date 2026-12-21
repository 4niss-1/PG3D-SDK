//Type is in global namespace

public class TankController : MonoBehaviour, 丂丘东丈三丏专丈专
{
	internal static TankController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	public TankObject tankObject; //Field offset: 0x20
	internal TankDamageable 丄业业丅丐丅丆业丙; //Field offset: 0x28
	internal PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x30
	private List<Player_move_c> 丘丙丂丟丄三一丘丂; //Field offset: 0x38
	public Single[] resurrectSpeed; //Field offset: 0x40
	internal float 丄丞丁下一世丂丘丌; //Field offset: 0x48
	public float timeToMoveBack; //Field offset: 0x4C
	private float 东丏丈丁下丘上丗世; //Field offset: 0x50
	private float 丘丑丝世丌丝丑丁丕; //Field offset: 0x54
	internal float 丆丆丝丞不丒丆丄丁; //Field offset: 0x58
	public TrainPathController trainPath; //Field offset: 0x60
	internal bool 丐丞且丏丗丝世万丞; //Field offset: 0x68
	[SerializeField]
	private List<HitBox> _listAdditionalTankPoint; //Field offset: 0x70
	[CompilerGenerated]
	private Action 万万万丌世世一丞丕; //Field offset: 0x78

	public event Action 万万万丌世世一丞丕
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal bool 丁丘专三丂万丐丅丐
	{
		internal get { } //Length: 137
	}

	internal bool 七丁丌东丂丞丛专丑
	{
		internal get { } //Length: 64
	}

	internal bool 丆世丆丐且万丌不丌
	{
		internal get { } //Length: 83
	}

	internal List<HitBox> 且业丒业世丌丂万一
	{
		internal get { } //Length: 5
	}

	public TankController() { }

	[CompilerGenerated]
	public void add_onEndReached(Action 丒丂丐丘丂三丅丐丕) { }

	public int AttackPlayersOnTram() { }

	private void Awake() { }

	public 业东丘且丕一专专丞 GetCheckpointsProgress() { }

	public float GetCurrentDistanceProgress() { }

	public float GetCurrentProgress() { }

	public float GetDistanceProgressFor(float 丟丁丆丗丆丂丆与丐) { }

	public void OnCheckpointReached(TramPath 与丐丒丒与专上丕东) { }

	private void OnDestroy() { }

	public void OnEndReached(TramPath 与丐丒丒与专上丕东) { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public void OnTankDestroyed() { }

	public void RegisterMyPlayerInTram(bool 丗丘丕与丑丗且丐丛) { }

	public void RegisterTankObject(TankObject 三且丙世专三丟业丂) { }

	[CompilerGenerated]
	public void remove_onEndReached(Action 丒丂丐丘丂三丅丐丕) { }

	private void Update() { }

	internal void 丁一七丟丝丁下七丗() { }

	internal void 七丆丁丑一与丐一丘() { }

	internal void 丆与万不世且丐丘且() { }

	internal void 丆与上丏丝丁万不丕() { }

	private void 三不丌丕专丂丅七一(TramPath 与丐丒丒与专上丕东) { }

	private void 三不丝一丙上丐丙三(int 世下专上丁丂丘三丌) { }

	private void 下不丒上丛上丐丘丅(int 世下专上丁丂丘三丌) { }

	internal bool 丐丌丄下丘丂丏丒三() { }

	private bool 丒下丝上丗丗一丂丈(Player_move_c 且丈丂下万专丆丅丅) { }

	private void 丕不丄且丞丗丛丄业(float 丟丁丆丗丆丂丆与丐) { }

	private bool 丕世业上丈丕且与丕(Player_move_c 且丈丂下万专丆丅丅) { }

	internal bool 丕丘东丐丑丅丙丁丈() { }

	internal void 世丕丄东丒丏万丞丛(float 不七业丕丆上丆丕下) { }

	internal bool 丘丆丌东上丟丗丐与() { }

	internal void 丙丅丄丌七丑丂丒且(float 不七业丕丆上丆丕下) { }

	internal List<HitBox> 丙且丗上丙丐上丝丛() { }

	private void 东三上丑丗丗丕东丅(float 丁丝专东丗一丈七三) { }

	private void 丟丗丌丅丅三丄丙丌(float 丟丁丆丗丆丂丆与丐) { }

}
