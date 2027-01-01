//Type is in global namespace

public class PunTurnManager : PunBehaviour
{
	public const byte TurnManagerEventOffset; //Field offset: 0x0
	public const byte EvMove; //Field offset: 0x0
	public const byte EvFinalMove; //Field offset: 0x0
	public float TurnDuration; //Field offset: 0x28
	public 七丐万丕丛丘与丈东 TurnManagerListener; //Field offset: 0x30
	private readonly HashSet<东丌不丁万万万丒七> 丞不专世丌丘世丏丟; //Field offset: 0x38
	private bool 丈丒上丙业丈丗下且; //Field offset: 0x40

	public bool 万专世丐丅与七上丆
	{
		 get { } //Length: 114
	}

	public int 丈丗业丛丟丈万下万
	{
		 get { } //Length: 353
		private set { } //Length: 448
	}

	public bool 下东且且丝丝与丗丆
	{
		 get { } //Length: 447
	}

	public bool 丑专三三业丂七一丙
	{
		 get { } //Length: 175
	}

	public float 丙丗丛丟丌丅下不业
	{
		 get { } //Length: 438
	}

	public float 丞与丗不丆丆丅且丛
	{
		 get { } //Length: 412
	}

	public PunTurnManager() { }

	public void BeginTurn() { }

	public float get_ElapsedTimeInTurn() { }

	public bool get_IsCompletedByAll() { }

	public bool get_IsFinishedByMe() { }

	public bool get_IsOver() { }

	public float get_RemainingSecondsInTurn() { }

	public int get_Turn() { }

	public bool GetPlayerFinishedTurn(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void OnEvent(byte 丅七上丝丑下世丁与, object 丒丑丐丐丙三丙丐丅, int 下丈丙丐上世专专下) { }

	public override void OnPhotonCustomRoomPropertiesChanged(Hashtable 丛与丂丒丐丝专丅业) { }

	public void SendMove(object 三万丈丆丕丒丛上丗, bool 下丟专丐三丈丐七专) { }

	private void Start() { }

	private void Update() { }

	private void 丒与三丐丑且且丈万(int 丁丗世下七丒丑丏丒) { }

}
