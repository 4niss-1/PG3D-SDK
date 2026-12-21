//Type is in global namespace

internal sealed class RedLightController : VTableHolder, 丂丘东丈三丏专丈专
{
	public enum 丁丏丈万丅与丝万丞 : int
	{
		Moved = 0,
		TimedOut = 1,
		Damaged = 2,
	}

	public enum 丌丈丒丐且七丁丏丈 : byte
	{
		None = 0,
		Waiting = 1,
		InMatch = 2,
	}

	public static RedLightController Instance; //Field offset: 0x0
	public Transform startPoint; //Field offset: 0x30
	public Transform finishPoint; //Field offset: 0x38
	public RedLightDoll doll; //Field offset: 0x40
	public RedLightSoundSystem soundSystem; //Field offset: 0x48
	public double matchTime; //Field offset: 0x50
	public double maxRunningTime; //Field offset: 0x58
	public double minRunningTime; //Field offset: 0x60
	public double maxStoppingTime; //Field offset: 0x68
	public double minStoppingTime; //Field offset: 0x70
	public double stoppingDamageDelay; //Field offset: 0x78
	public double damageAmount; //Field offset: 0x80
	public double damageFrequency; //Field offset: 0x88
	public int minTrapsPercent; //Field offset: 0x90
	public int maxTrapsPercent; //Field offset: 0x94
	public float jumpCoef; //Field offset: 0x98
	public float speedCoef; //Field offset: 0x9C
	public double stopSafeTime; //Field offset: 0xA0
	public double inertionCoef; //Field offset: 0xA8
	private bool 丐丝丝丞丙丞丐丘丙; //Field offset: 0xB0
	private int 丅不丟丑丘东丁丕三; //Field offset: 0xB4
	private float 丗与丕丏且丞且专丙; //Field offset: 0xB8
	internal double 丘丑丂东丈且丗丕不; //Field offset: 0xC0
	private String[] 世一不三专丒丄与万; //Field offset: 0xC8
	private String[] 丝万丕万丄与万专丌; //Field offset: 0xD0
	private bool 丏丟丛东丅丕丟东东; //Field offset: 0xD8
	private float 丂与万业三丆丂一丐; //Field offset: 0xDC
	private float 丝下丕丂丂专万业丗; //Field offset: 0xE0
	private double 丆下且丝丝丒专丗不; //Field offset: 0xE8
	private List<Double> 下丘世一万与丒七丁; //Field offset: 0xF0
	public List<TrapsSector> trapsSectors; //Field offset: 0xF8
	private float 丗丈世七三丂业东丞; //Field offset: 0x100
	private float 丟丐丕世丐东丞七丆; //Field offset: 0x104
	private bool 丟丏丆丞与丌万丒上; //Field offset: 0x108
	private bool 下丐专上一丁专且丐; //Field offset: 0x109
	private int 丐专万七丙上万东丛; //Field offset: 0x10C
	private float 下万丌丆丘丏丛丐丟; //Field offset: 0x110
	internal float 东丆丌丆一东三丞丒; //Field offset: 0x114
	private int 丏丒下丐丁上业专下; //Field offset: 0x118
	private 丁丏丈万丅与丝万丞 万丟丏与丅世丛丑丛; //Field offset: 0x11C
	private bool 专丝丏丞丌丆丑丑丕; //Field offset: 0x120
	private float 丐一丐丏万丞丞丄丄; //Field offset: 0x124
	private 丌丈丒丐且七丁丏丈 专一丙东三丅丁丐丙; //Field offset: 0x128
	internal Dictionary<String, 丅一三丝丅丗丅不三> 丞世丁丐专丅丄丐丏; //Field offset: 0x130

	public bool 丂丅万丘丅上七丐且
	{
		 get { } //Length: 63
	}

	internal bool 丂丒万一丟丌丁上且
	{
		internal get { } //Length: 24
	}

	internal bool 七不上丑丕东丕丑下
	{
		internal get { } //Length: 8
	}

	internal float 丅丝丒丙丙丄丏丒丞
	{
		internal get { } //Length: 105
	}

	internal string 丅丟丑丈丗丕丏业丞
	{
		internal get { } //Length: 361
	}

	private double 丆丁业七丄丕丘世且
	{
		private get { } //Length: 437
	}

	internal bool 下下万七下丘三业丈
	{
		internal get { } //Length: 136
	}

	private double 丐东丁万丘与业丑与
	{
		private get { } //Length: 147
	}

	internal bool 丑与且丅七丒丑东且
	{
		internal get { } //Length: 11
	}

	internal bool 丒丄丂丞七上丗世丂
	{
		internal get { } //Length: 8
	}

	public bool 丗丈丏三丏丕丁不丝
	{
		 get { } //Length: 26
	}

	internal static int 丗丐一专七丗丑丛且
	{
		internal get { } //Length: 386
	}

	internal 丁丏丈万丅与丝万丞 且丙丙丘万丞业丘丂
	{
		internal get { } //Length: 7
	}

	public double 丘业丌东丄丐三丒丂
	{
		 get { } //Length: 110
	}

	internal 丌丈丒丐且七丁丏丈 丙世丄丑三丘丌丛三
	{
		internal get { } //Length: 8
	}

	private double 丙丝万丌丟业三上丛
	{
		private get { } //Length: 214
	}

	internal bool 业丈下丟丂丞七丁丞
	{
		internal get { } //Length: 120
	}

	internal static bool 丝丈专上丅下万丕丈
	{
		internal get { } //Length: 267
	}

	private int 丝专丆丑丕业丐下丐
	{
		private get { } //Length: 206
	}

	public RedLightController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public bool get_disableAnyMoving() { }

	public double get_goTimer() { }

	public bool get_isCurrentDelayStopper() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void Update() { }

	public void UpdatePlayerScores() { }

	private void 一一一丘业上丏丐丌() { }

	internal bool 一丁一业丁丒业丟丙() { }

	internal 丁丏丈万丅与丝万丞 丁七丏世丁丆七三东() { }

	internal void 丂与与丏专上丁丌丑() { }

	internal bool 丄七东丒且七丌世丄() { }

	private void 丄下丘且丌丟丒丅丏(int 丅丛丛丈丝丗丛丏专) { }

	internal bool 丄丞不丕七丑丁七丁() { }

	private void 丅丗丆专丁丘丆丏业() { }

	internal 丌丈丒丐且七丁丏丈 丅东丘丛上丑业上一() { }

	internal void 丆三丕丌丏丏丟丑七() { }

	internal static bool 万一专世丘下与不世() { }

	private void 万七一丅丌世万丆不() { }

	internal float 丈丁丂一丟丐丌且业() { }

	private int 丈七七且丟与丑丌丈() { }

	private bool 丈丈丞丛下与三三丟(int 世专丏丘丌下业与丄) { }

	private void 丈下丏丌且业丛丒丁(Hashtable 丄丛丅万三三丌丐不) { }

	private void 丈不丐三丙丐丆丂丁() { }

	internal string 丈与丙万一丘且七丕() { }

	private void 三东七丆七丌丈不丝() { }

	private double 上七一丟丛不丘业丕() { }

	private void 下三万丐业丝三业丆() { }

	private void 下丞丆丅丆丙丙业丟() { }

	private void 丌丕七丁丕丛不东与() { }

	internal void 与不丈世一下丗丅丙(NetworkStartTable 丂下与丞丏丟三且业) { }

	private void 丏万丘上一丞世万丛() { }

	private double 丏丐丌丟丕丒三万一() { }

	private void 丏丕且七且上不丈丅(bool 丒丝丌丈丞丗专上专) { }

	internal bool 丐业丑三丗与丗丛丘() { }

	private void 丑丐与丙丑丒一丝丛() { }

	private void 专丕丂丛丆丏东丕世() { }

	private void 且丑丝丆一丈丐且丐() { }

	internal bool 世上丑丞丅丗丏丐丑() { }

	private double 世下下丘丅丅丝丛下() { }

	internal void 世专丛丁与丁业丗丌() { }

	private void 丘丕丅丑丂丘丙丕丆() { }

	private void 丙一与且丟业丛专丞() { }

	private void 丙丁丝东专七丝丛业(丁丏丈万丅与丝万丞 万丟丏与丅世丛丑丛) { }

	internal void 丙丈业丙丌丘丞丐三() { }

	private bool 业丂丂丞丞一丅七丈(int 世专丏丘丌下业与丄) { }

	internal 丌丈丒丐且七丁丏丈 业万丐丒不丑不三下() { }

	private void 业丐丗与下丒丕丆三() { }

	internal void 业丑东上七专丒丟丟() { }

	private void 业丗三丟丟丄七丙不(丌丈丒丐且七丁丏丈 世丐丏丛东丈丒与万) { }

	internal bool 丛与丙丕丕丟丕丙丄() { }

	private void 丛业与丒专三万丟丑(int 丞万且丆三丂一丆三) { }

	private void 东丂不丘丑业三业丈(float 一丘丄一丆三丛丝丏) { }

	internal static int 丝七万上东世东丂丐() { }

	internal void 丝丏丙丏丗丅丛东丒() { }

}
