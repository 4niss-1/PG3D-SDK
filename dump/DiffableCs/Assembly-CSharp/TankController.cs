//Type is in global namespace

public class TankController : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	internal static TankController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	public TankObject tankObject; //Field offset: 0x20
	internal TankDamageable 专丂东专业业东与丆; //Field offset: 0x28
	internal PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x30
	private List<Player_move_c> 丄丐且下不一不丘丌; //Field offset: 0x38
	public float[] resurrectSpeed; //Field offset: 0x40
	internal float 丐丄丞上丗丆丄丈丈; //Field offset: 0x48
	public float timeToMoveBack; //Field offset: 0x4C
	private float 丞丝丟丛一业下丁丕; //Field offset: 0x50
	private float 丄丐丏一丗丅东三丕; //Field offset: 0x54
	internal float 丙丐丂一一丐丁丒丗; //Field offset: 0x58
	public TrainPathController trainPath; //Field offset: 0x60
	internal bool 丘上七专丘丗丏丂丐; //Field offset: 0x68
	[SerializeField]
	private List<HitBox> _listAdditionalTankPoint; //Field offset: 0x70
	[CompilerGenerated]
	private Action 丒一三丘七丐三丈下; //Field offset: 0x78

	public event Action 丒一三丘七丐三丈下
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal bool 丁丅下下不丈世丗丗
	{
		 get { } //Length: 83
	}

	internal List<HitBox> 上世丒不丁丝丞丆丈
	{
		 get { } //Length: 5
	}

	internal bool 丘与丟丙丑下丌丂丏
	{
		 get { } //Length: 64
	}

	internal bool 丞世一丗东七一丁丐
	{
		 get { } //Length: 137
	}

	public TankController() { }

	[CompilerGenerated]
	public void add_onEndReached(Action 丁丗世下七丒丑丏丒) { }

	public int AttackPlayersOnTram() { }

	private void Awake() { }

	public 丂丆丆丟丕丂丘丄世 GetCheckpointsProgress() { }

	public float GetCurrentDistanceProgress() { }

	public float GetCurrentProgress() { }

	public float GetDistanceProgressFor(float 丝业丙丁丗丄丕丄丏) { }

	public void OnCheckpointReached(TramPath 丟丞万且万丁丏不不) { }

	private void OnDestroy() { }

	public void OnEndReached(TramPath 丟丞万且万丁丏不不) { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void OnTankDestroyed() { }

	public void RegisterMyPlayerInTram(bool 丒丒业万专丗丆丁专) { }

	public void RegisterTankObject(TankObject 丐丅业丟丌下丄不世) { }

	[CompilerGenerated]
	public void remove_onEndReached(Action 丁丗世下七丒丑丏丒) { }

	private void Update() { }

	private bool 丄丙七丘丅三丅丗丑(Player_move_c 丘丂三丕与丛东一业) { }

	private void 万丄业丗万丌丛丟丙(TramPath 丟丞万且万丁丏不不) { }

	internal bool 三丑业丁下丁丏丏东() { }

	internal bool 上丌丂丅七万上一丘() { }

	internal void 下丐丗一丂丆丕下丅(float 丄丄丅丁丙丌丁丞丞) { }

	private void 丌上东不丅丝与与下(float 丝业丙丁丗丄丕丄丏) { }

	internal void 丏丙业万丂丞丟丝丌(float 丄丄丅丁丙丌丁丞丞) { }

	internal bool 丐丁三丅三丞丟丅丑() { }

	private void 丐下丂丈丐专丂丆且(int 丒丗与七丞丕丝丁下) { }

	internal List<HitBox> 专丅丄丆东丏上一丅() { }

	private void 专丈丏不万丕业世与(float 丝业丙丁丗丄丕丄丏) { }

	internal void 丗丐丐丛丈丈业丈丗() { }

	internal void 且丅丑上专丂丂七三() { }

	private bool 丕丆且丈三丞丏七丐(Player_move_c 丘丂三丕与丛东一业) { }

	private void 丘且丟丕专下丁丆丗(float 丗专丏丟且且丁一世) { }

	private void 丝七不丄丞丘丝东七(int 丒丗与七丞丕丝丁下) { }

	internal void 丞丆不与丆万丁丐丟() { }

	internal void 丞丏三丝万七丟丒三() { }

}
