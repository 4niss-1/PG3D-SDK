//Type is in global namespace

public class TramController : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	internal static TramController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	public TramPath startPath; //Field offset: 0x20
	[HideInInspector]
	public List<TramPath> allPath; //Field offset: 0x28
	[HideInInspector]
	public List<TramPath> checkpoints; //Field offset: 0x30
	public TramObject tramObject; //Field offset: 0x38
	internal PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x40
	private List<Player_move_c> 丄丐且下不一不丘丌; //Field offset: 0x48
	public float timeToSyncTram; //Field offset: 0x50
	public float timeToMoveBack; //Field offset: 0x54
	private double 丑丒且丌丕世上丛丆; //Field offset: 0x58
	private float 丞丝丟丛一业下丁丕; //Field offset: 0x60
	private float 专业丂一下丘且万业; //Field offset: 0x64
	private int 三不上丐不专丏世丅; //Field offset: 0x68
	private float 业丆丙丌且三东丐三; //Field offset: 0x6C

	public TramController() { }

	public int AttackPlayersOnTram() { }

	private void Awake() { }

	public 丂丆丆丟丕丂丘丄世 GetCheckpointsProgress() { }

	public 丂丆丆丟丕丂丘丄世 GetCheckpointsProgressFor(float 丂丏丂与世丝丙丏上) { }

	public float GetCurrentDistanceProgress() { }

	public float GetCurrentProgress() { }

	public float GetDistanceProgressFor(float 丝业丙丁丗丄丕丄丏) { }

	public TramPath GetPathByIndex(int 丒丐丑万丝丗七丕丑) { }

	public void OnCheckpointReached(TramPath 丟丞万且万丁丏不不) { }

	private void OnDestroy() { }

	public void OnEndReached(TramPath 丟丞万且万丁丏不不) { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void RegisterMyPlayerInTram(bool 丒丒业万专丗丆丁专) { }

	public void RegisterTramObject(TramObject 万丏万丂且丂专丞丅) { }

	public void ResetForNewMatch() { }

	public void SendGateAttack() { }

	private void Update() { }

	private bool 丄丙七丘丅三丅丗丑(Player_move_c 丘丂三丕与丛东一业) { }

	private void 丌上东不丅丝与与下(float 丝业丙丁丗丄丕丄丏) { }

	private void 不不丁丑不丈丟丒丛(double 丐业丁丞不丕且与七) { }

	private void 丐下丂丈丐专丂丆且(int 丒丗与七丞丕丝丁下) { }

	private void 专丐丟丂丂世丏丒与(float 丂一上丘与丑三丕丏) { }

	private bool 丕丆且丈三丞丏七丐(Player_move_c 丘丂三丕与丛东一业) { }

	private void 丝七不丄丞丘丝东七(int 丒丗与七丞丕丝丁下) { }

}
