//Type is in global namespace

public class TramController : MonoBehaviour, 丂丘东丈三丏专丈专
{
	internal static TramController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	public TramPath startPath; //Field offset: 0x20
	[HideInInspector]
	public List<TramPath> allPath; //Field offset: 0x28
	[HideInInspector]
	public List<TramPath> checkpoints; //Field offset: 0x30
	public TramObject tramObject; //Field offset: 0x38
	internal PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x40
	private List<Player_move_c> 丘丙丂丟丄三一丘丂; //Field offset: 0x48
	public float timeToSyncTram; //Field offset: 0x50
	public float timeToMoveBack; //Field offset: 0x54
	private double 上丌且丞丆丆丙丞丅; //Field offset: 0x58
	private float 东丏丈丁下丘上丗世; //Field offset: 0x60
	private float 一七丕丈丗业丈且世; //Field offset: 0x64
	private int 丙丐一丈丆万且丏丘; //Field offset: 0x68
	private float 丈丏丄丙丙丆丂丗丞; //Field offset: 0x6C

	public TramController() { }

	public int AttackPlayersOnTram() { }

	private void Awake() { }

	public 业东丘且丕一专专丞 GetCheckpointsProgress() { }

	public 业东丘且丕一专专丞 GetCheckpointsProgressFor(float 业丈且丞三与丟丙丞) { }

	public float GetCurrentDistanceProgress() { }

	public float GetCurrentProgress() { }

	public float GetDistanceProgressFor(float 丟丁丆丗丆丂丆与丐) { }

	public TramPath GetPathByIndex(int 丄三东丂丘丅丅丄一) { }

	public void OnCheckpointReached(TramPath 与丐丒丒与专上丕东) { }

	private void OnDestroy() { }

	public void OnEndReached(TramPath 与丐丒丒与专上丕东) { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public void RegisterMyPlayerInTram(bool 丗丘丕与丑丗且丐丛) { }

	public void RegisterTramObject(TramObject 丒且三丗丗丁丟丌专) { }

	public void ResetForNewMatch() { }

	public void SendGateAttack() { }

	private void Update() { }

	private void 丆世丞丄与东一丂万(double 丄且丙丐上丞丅且丅) { }

	private void 三不丝一丙上丐丙三(int 世下专上丁丂丘三丌) { }

	private void 三丑丕上一丙丙上丒(float 丅丆七世不丝丁丝丂) { }

	private void 下不丒上丛上丐丘丅(int 世下专上丁丂丘三丌) { }

	private bool 丒下丝上丗丗一丂丈(Player_move_c 且丈丂下万专丆丅丅) { }

	private void 丕不丄且丞丗丛丄业(float 丟丁丆丗丆丂丆与丐) { }

	private bool 丕世业上丈丕且与丕(Player_move_c 且丈丂下万专丆丅丅) { }

}
