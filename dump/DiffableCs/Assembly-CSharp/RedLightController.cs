//Type is in global namespace

internal sealed class RedLightController : VTableHolder, 业丐丌专七丞丙丘丌
{
	internal enum 丑丈丆丅丅丝与丅丝
	{
		None = 0,
		Waiting = 1,
		InMatch = 2,
	}

	internal enum 丝专丙专丑丂丝丒东
	{
		Moved = 0,
		TimedOut = 1,
		Damaged = 2,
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
	private bool 一丄三丘万丒不丌丛; //Field offset: 0xB0
	private int 一丅丑东丈丕万丟下; //Field offset: 0xB4
	private float 丕丄万且丅丈上东丛; //Field offset: 0xB8
	internal double 丁丒万丆丒丅丌丙丗; //Field offset: 0xC0
	private string[] 且丘世丞丅不丛丄三; //Field offset: 0xC8
	private string[] 业丝业三丅丛丕与丈; //Field offset: 0xD0
	private bool 丕丑丈丘与专丑丑丄; //Field offset: 0xD8
	private float 不不丐丂万三世一丒; //Field offset: 0xDC
	private float 丛丑世丏丝丕丅丙丝; //Field offset: 0xE0
	private double 丘下下丙丗丏世不丛; //Field offset: 0xE8
	private List<double> 丟七一一丝丒丘丁丗; //Field offset: 0xF0
	public List<TrapsSector> trapsSectors; //Field offset: 0xF8
	private float 丌一专万丞丅丌与下; //Field offset: 0x100
	private float 丘专世万丈丟丈丘丘; //Field offset: 0x104
	private bool 丈东丂丛丘丙且七丒; //Field offset: 0x108
	private bool 丘三丄且丆丛丘丆丏; //Field offset: 0x109
	private int 丁专丕丟不不不丐丈; //Field offset: 0x10C
	private float 丝丟丒丘丘丙丗丟丟; //Field offset: 0x110
	internal float 丂丒业与且上丆丘万; //Field offset: 0x114
	private int 东丅丕一丛丌丑三一; //Field offset: 0x118
	private 丝专丙专丑丂丝丒东 丈丁丞丘与三丛丐丛; //Field offset: 0x11C
	private bool 丒丂东丑丘丏丗丆一; //Field offset: 0x120
	private float 丕丙丄丟丈且万丈丛; //Field offset: 0x124
	private 丑丈丆丅丅丝与丅丝 业丞与七丕丈七且丝; //Field offset: 0x128
	internal Dictionary<string, 专与丂不丞丘丅丅丒> 丝丝且与丙且三一丅; //Field offset: 0x130

	public bool 一丆且丝东下丄且丕
	{
		 get { } //Length: 26
	}

	private double 一世丐丌丄且丐一丛
	{
		 get { } //Length: 147
	}

	public double 丁丘丄不丑丞丐三万
	{
		 get { } //Length: 110
	}

	private double 七丕东丏丏丁丒三丗
	{
		 get { } //Length: 437
	}

	public bool 丅且丟丄一丒丕丂丁
	{
		 get { } //Length: 63
	}

	internal string 丆丙三七丕三丏丕不
	{
		 get { } //Length: 361
	}

	internal bool 丈且丞与世丄丁万且
	{
		 get { } //Length: 24
	}

	internal 丝专丙专丑丂丝丒东 下丛上丟丏不丟丙且
	{
		 get { } //Length: 7
	}

	internal static int 丌丕丐丑丘丈业丄丛
	{
		 get { } //Length: 386
	}

	internal bool 丏丒上丕丏丂丌丂上
	{
		 get { } //Length: 136
	}

	internal bool 丒上丛丕丛业东业东
	{
		 get { } //Length: 120
	}

	private int 丗丙一丑丕丛丏不丈
	{
		 get { } //Length: 206
	}

	internal float 丕丆丂丕且且丐上下
	{
		 get { } //Length: 105
	}

	internal bool 丕上七三且丙丁丅丛
	{
		 get { } //Length: 11
	}

	internal 丑丈丆丅丅丝与丅丝 丕丟丟万丈丌丅丞丈
	{
		 get { } //Length: 8
	}

	internal static bool 丘不丅丞丈丄丄丐丆
	{
		 get { } //Length: 267
	}

	internal bool 丙丑丂丄丅丏上丟丕
	{
		 get { } //Length: 8
	}

	private double 丛专专万上丆丘丅业
	{
		 get { } //Length: 214
	}

	internal bool 丛业丐丝专一世丐上
	{
		 get { } //Length: 8
	}

	public RedLightController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public bool get_disableAnyMoving() { }

	public double get_goTimer() { }

	public bool get_isCurrentDelayStopper() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void Update() { }

	public void UpdatePlayerScores() { }

	internal void 丁一丘业丈丝丌七一() { }

	private void 丁万丁东丁且丌丏七() { }

	internal bool 丁且丘丕丟丒上三丝() { }

	private void 丂万丗世东三丆丌上() { }

	internal 丑丈丆丅丅丝与丅丝 丂丌丛不丅下世丛且() { }

	private void 丂不世丕一丂丕丝三(int 业下丘与丏三丁丌丆) { }

	internal 丑丈丆丅丅丝与丅丝 丂丙下专丌丄丑丈丝() { }

	internal void 七丅七丅丒丈上与丘(NetworkStartTable 不丄与七丛一丙丕东) { }

	internal string 丄丂丑丗七世丒丏丐() { }

	private void 丄上丘丕东丒丘丘下() { }

	private void 丄丏丄丈丈世丝不丙(丝专丙专丑丂丝丒东 丈丁丞丘与三丛丐丛) { }

	private void 丅丁丒丘丁丁不丄丏(float 七丁三丆世不东七丂) { }

	private double 丆上一丘业上丅丐世() { }

	private int 丈一丛丈专丒上且丅() { }

	private void 丈丘七丂世丅丑丑丟() { }

	internal void 三丁丕丗丞上不三丏() { }

	internal bool 三丞七丒与丙三丄丈() { }

	private void 上丅丆丞丛丕丄东专() { }

	private bool 上与且丄东丌丈丝业(int 东丄三丑丁丁丌丏丙) { }

	internal void 上丟丝丅丈且丘丑万() { }

	private void 下丑不丄上不丏丘丁() { }

	internal void 丌丕丏丂丏专专丟丑() { }

	private void 不丌丁下丞丁与丟且() { }

	internal float 不丌丂丂丁丗专东丕() { }

	private double 丑丑七业东丈丝东东() { }

	private void 丑丗丘丂上丌不三丝() { }

	internal void 丒丆且七万专丒丈丝() { }

	private void 专丁且专丐丘丈丅丈() { }

	private void 专丆丒东丆丛一丒丄(int 丕丂丙丝下东上与丒) { }

	internal static bool 专丑丈丏且业丏一万() { }

	internal void 专丑丐世三不上丈丅() { }

	private void 丗丁一万丝丅世专三(Hashtable 丛与丂丒丐丝专丅业) { }

	private void 丗丘不上万丂一丝业(bool 丑三丐业丁上丞丌丛) { }

	private void 且丒丟丞不丐丝东丌() { }

	private void 丕丅丁上丄七与不丞() { }

	private double 丕三不丗丁丞丁丈一() { }

	internal bool 丕专东丗丁且上丆专() { }

	private void 世丈丝丟丂丂丒世丗() { }

	private void 丙丑丄三丆东丈专一() { }

	internal bool 丛一且丑与上丈丂业() { }

	private void 丛丑东上丟丞世东丑() { }

	internal static int 东七丅丂丐三丞丏丛() { }

	private void 东与丕丂丘专丞丛丟() { }

	internal bool 丝丒丌丛与丐上一丐() { }

	internal bool 丝业丏不丕丗七上丕() { }

	private void 丞丌业专丈丄世丂业(丑丈丆丅丅丝与丅丝 丄丞丑丟丌丏丆丛下) { }

	internal 丝专丙专丑丂丝丒东 丞丗丐丒丝下丕丑丏() { }

	private bool 丟专丒与三丝丁丐丄(int 东丄三丑丁丁丌丏丙) { }

}
