//Type is in global namespace

public class PunTurnManager : PunBehaviour
{
	public const byte TurnManagerEventOffset; //Field offset: 0x0
	public const byte EvMove; //Field offset: 0x0
	public const byte EvFinalMove; //Field offset: 0x0
	public float TurnDuration; //Field offset: 0x28
	public 丏不丕上与七不丒三 TurnManagerListener; //Field offset: 0x30
	private readonly HashSet<万不丝丐丝丘丈且丌> 丄丌一三丘丗丄一丁; //Field offset: 0x38
	private bool 一业专丝丟丒一上丁; //Field offset: 0x40

	public float 丈下丆且丝业丆丒七
	{
		 get { } //Length: 438
	}

	public private int 丌丑万一丝丗丛七东
	{
		 get { } //Length: 353
		private set { } //Length: 448
	}

	public bool 丐丆丄丕丘万丈一丝
	{
		 get { } //Length: 447
	}

	public bool 丐东且丄丗东丄丐不
	{
		 get { } //Length: 175
	}

	public bool 且业专丑与上丘七丕
	{
		 get { } //Length: 114
	}

	public float 丛丝丗专与世七上万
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

	public bool GetPlayerFinishedTurn(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public void OnEvent(byte 丄一一丁万三且万丆, object 且三专不丗不丄下丙, int 丝丟世丕丟丝一一七) { }

	public virtual void OnPhotonCustomRoomPropertiesChanged(Hashtable 丄丛丅万三三丌丐不) { }

	public void SendMove(object 万丆丑丐丐丆丌丐丛, bool 丁七丐专丙且东不丕) { }

	private void Start() { }

	private void Update() { }

	private void 丐专丏丑下丙丂丈丏(int 丒丂丐丘丂三丅丐丕) { }

}
