//Type is in global namespace

internal sealed class FreePlayModeController : OnlineModeController
{
	internal const int 丁丅三丝丘与丛丅三; //Field offset: 0x0
	public FreeplayModeVehicleController vehicleController; //Field offset: 0x330
	public FreeplayScoreController timeScoreController; //Field offset: 0x338
	public 七万丞下一丐三丞三 squadUiController; //Field offset: 0x340
	private FreeplayVehicleSpawnSelector 丗丕丌万丕下万丞一; //Field offset: 0x348
	[SerializeField]
	private AudioClip carSpawnSound; //Field offset: 0x350
	internal 丘上丈丞一丟下丝与 且丟丟丕丏万丏丞丛; //Field offset: 0x358
	[SerializeField]
	private AudioSourcesManager audioManager; //Field offset: 0x360

	internal virtual bool 丆丑丑丄与丒丏丄与
	{
		internal get { } //Length: 3
	}

	internal bool 丆丗丁上且丌世丒丏
	{
		internal get { } //Length: 27
	}

	internal FreeplayVehicleSpawnSelector 且丅丒与丌与丑丆丆
	{
		internal set { } //Length: 159
	}

	public FreePlayModeController() { }

	public virtual void Initialize() { }

	public virtual void LocalEndMode(BaseConditionEndRound 丕世七丑丘丘丕丈万) { }

	private void OnDestroy() { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 丅丆丏丄七丂丑世七) { }

	private void OnPhotonPlayerDisconnected(万不丝丐丝丘丈且丌 丅丆丏丄七丂丑世七) { }

	private void Start() { }

	internal void 一世世丙丏丂丞丗丌(FreeplayVehicleSpawnSelector 丒丂丐丘丂三丅丐丕) { }

	internal virtual bool 丆丏丈丗丝上东丄且() { }

	protected virtual void 丆东丑丛下三丕东不() { }

	internal virtual void 丈三丄丕丛业丑丁丆(AudioSourseOnOff 丛丞七不上丘丒丆上) { }

	internal bool 三丏下且丄丌七业丒(FreeplayVehicleOwner 丄丂丒三业七丝丟世) { }

	internal bool 下丑丝丆丑丗丕一七() { }

	internal void 下丞丘下上丕丑七且() { }

	internal void 不丝丈丟丒丘三丆丝(NetworkStartTable 丂丘丛且丆丌丘与丌) { }

	internal virtual void 丏丄丘丒丄丙丌丗丆() { }

	internal virtual bool 丏万且世丒丙下丈丈() { }

	internal void 丏东丈与一丈丗丐东(Player_move_c 丐丘三丈丘不上专丆, bool 丞且万丈世且丐不丗) { }

	internal virtual bool 丏东丟丈东丂世丈一(且不丑丈且丟丏丝丒 且专丆丑与丂丟不与) { }

	private void 丐上丁丂上丂三业丛(万丏不世丌三三丐且 三丁一丟一上丘一专) { }

	internal void 专丙上丈世丒丆丗丂(string 丙丞丝丘丂丕丌东丞, NetworkStartTable 且丈丂下万专丆丅丅) { }

	internal bool 丗丂与丂丂万三下东(string 上丗丗丒东丑丈丄丏) { }

	[CompilerGenerated]
	private void 丗丘与丑丗丈丒万世() { }

	private void 世下世三丟七业丆丝() { }

	protected virtual void 丘与丏丛万丐丂世不() { }

	internal virtual bool 丙丒丐丌世专业与丆(AudioSourseOnOff 丛丞七不上丘丒丆上) { }

	internal void 东东丞世丌东丙世丝() { }

	protected virtual void 东丝七且丕丅世丘不(bool 丄且东专丅丛丐一丏) { }

	internal bool 丞丝丅丐丙丄丂丐丄(Player_move_c 且丈丂下万专丆丅丅) { }

}
