//Type is in global namespace

internal sealed class PlayerTaskImposterMode : PGBehaviour
{
	public enum 丆丝业丁丑丒丝丂丈 : int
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
	private sealed class 丙丙丕三不丛丑丕下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterMode <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丙丙丕三不丛丑丕下(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private GameObject 七丙丗丕丑丅万丂与; //Field offset: 0x50
	internal bool 丒丞丛丅丄一七丆丄; //Field offset: 0x58
	[SerializeField]
	private ImposterRoomLocalization _roomLocalization; //Field offset: 0x60
	[SerializeField]
	internal GameObject hightlightObject; //Field offset: 0x68
	[SerializeField]
	internal 丆丝业丁丑丒丝丂丈 taskType; //Field offset: 0x70
	[SerializeField]
	private string taskLocalization; //Field offset: 0x78
	[SerializeField]
	internal string taskDescription; //Field offset: 0x80
	[SerializeField]
	internal bool dontFollow; //Field offset: 0x88
	internal Action<Int32> 万丟丒万一东不专丁; //Field offset: 0x90
	private int 丅一丁东丌七丛七不; //Field offset: 0x98
	private 丅丂丈丄丆丟专丟万 丝七丟业丗业业三世; //Field offset: 0x9C
	[SerializeField]
	private ParticleSystem particlesEffect; //Field offset: 0xA8

	public ImposterRoomLocalization 丄丐三下丄丝丙丌丐
	{
		 get { } //Length: 5
	}

	internal int 丐与丁下丐丟一丁丞
	{
		internal get { } //Length: 14
		internal set { } //Length: 33
	}

	internal Transform 丑丈丅丗丗丏七且丗
	{
		internal get { } //Length: 7
	}

	internal Vector3 丛丘不下一丐上丛丗
	{
		internal get { } //Length: 71
	}

	public PlayerTaskImposterMode() { }

	private void Awake() { }

	public ImposterRoomLocalization get_RoomLocalization() { }

	private void Update() { }

	internal void 丂丁业一丅丁丘世丈(Action<Int32> 丕且丆丑丛业三三下, int 丛丑七丘丒丐丝丝丘 = -1) { }

	internal void 丄丐丒七且丘丝七世() { }

	internal void 丅丝专与丘丐丄丘世() { }

	internal Vector3 丆一与丗丙丏与业与() { }

	internal void 不下丞丘丏三丈丘丈(int 丒丂丐丘丂三丅丐丕) { }

	internal void 与丆丌丄丂三七丆丗() { }

	[IteratorStateMachine(typeof(丙丙丕三不丛丑丕下))]
	private IEnumerator 丗丄下一丒丗丐且丌() { }

	internal int 丗丛丝丟丝丛丁丑与() { }

	internal Transform 且丅业三丕下东丁东() { }

	internal void 丘丐七一专世丑丑与() { }

}
