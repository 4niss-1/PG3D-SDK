//Type is in global namespace

internal sealed class PlayerTaskImposterMode : PGBehaviour
{
	internal enum 丘丟丆丌丒丏世丄丁
	{
		None = 0,
		NumSequence = 1,
		CodePanel = 2,
		EmergencyButton = 3,
		RepeatSequence = 4,
		TransferData = 5,
		Scan = 6,
		AlignThruster = 7,
		Calibration = 8,
		ClearOxygenFilter = 9,
		Ropes = 10,
		ShieldRepair = 11,
		ClearSection = 12,
		StabilizeControls = 13,
		ExploreSample = 14,
		FillCanister = 15,
		RefuelEngine = 16,
		EnergySliders = 17,
		ClearLayRoute = 18,
	}

	[CompilerGenerated]
	private sealed class 东丏丒下丟丙不一丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterMode <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 东丏丒下丟丙不一丝(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private GameObject 丗丝且专丐一上东七; //Field offset: 0x50
	internal bool 专万丛丘下丗一丏专; //Field offset: 0x58
	[SerializeField]
	private ImposterRoomLocalization _roomLocalization; //Field offset: 0x60
	[SerializeField]
	internal GameObject hightlightObject; //Field offset: 0x68
	[SerializeField]
	internal 丘丟丆丌丒丏世丄丁 taskType; //Field offset: 0x70
	[SerializeField]
	private string taskLocalization; //Field offset: 0x78
	[SerializeField]
	internal string taskDescription; //Field offset: 0x80
	[SerializeField]
	internal bool dontFollow; //Field offset: 0x88
	internal Action<int> 丙丒与一东东七丅丞; //Field offset: 0x90
	private int 丘且丞丐丏上丗丁丙; //Field offset: 0x98
	private 丝且世丝丐业丏丂丟 丅丝丕三业专丐丂丐; //Field offset: 0x9C
	[SerializeField]
	private ParticleSystem particlesEffect; //Field offset: 0xA8

	public ImposterRoomLocalization 不丒业三丈丝一丕丅
	{
		 get { } //Length: 5
	}

	internal int 丏丙下业丑丈丆丙丘
	{
		 get { } //Length: 14
		 set { } //Length: 33
	}

	internal Transform 丐一三丁专丛专丌丘
	{
		 get { } //Length: 7
	}

	internal Vector3 丒丆东丟与丌丘丄且
	{
		 get { } //Length: 71
	}

	public PlayerTaskImposterMode() { }

	private void Awake() { }

	public ImposterRoomLocalization get_RoomLocalization() { }

	private void Update() { }

	internal int 一丘丌丒丅丈丙丙七() { }

	internal Vector3 丂业世丛丙丘业一丝() { }

	internal void 七丂丗丗东上丂丅与() { }

	internal void 万丑丑万丂丅万世七(int 丁丗世下七丒丑丏丒) { }

	internal void 下不世丟不不丒丆丄() { }

	internal void 专丈丕丁丝丈不丑上(Action<int> 业下丆丐上丁丙不丟, int 三万丏丞业丗七万丒 = -1) { }

	[IteratorStateMachine(typeof(东丏丒下丟丙不一丝))]
	private IEnumerator 世三且丗丌丆丌丁丏() { }

	internal void 丝上且丌世丛万世上() { }

	internal Transform 丞且三且丂丈三不一() { }

	internal void 丟专丈世业丌丒不丘() { }

}
