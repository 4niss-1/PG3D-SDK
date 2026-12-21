//Type is in global namespace

public class SpawnDungeonMobeSetting : MonoBehaviour
{
	internal class AreaInfo
	{
		public Vector3 centerArea; //Field offset: 0x10
		public Vector3 sizeArea; //Field offset: 0x1C

		public AreaInfo() { }

	}

	internal class ListZoneSpawnDungeonSettings
	{
		public List<ZoneSpawnDungeonSettings> listZoneSpawn; //Field offset: 0x10

		public ListZoneSpawnDungeonSettings() { }

	}

	internal class PointSpawnDungeonSettings
	{
		public 丟丌七丒万丈三下丕 typeSpawnDungeonTask; //Field offset: 0x10
		public 与丅丌丒东丆丂丏丂 typeComplaexity; //Field offset: 0x14
		public List<AreaInfo> chaseListArea; //Field offset: 0x18
		public List<AreaInfo> patrolListArea; //Field offset: 0x20
		public float radiusCaptured; //Field offset: 0x28
		public List<Single> pointForPlayer; //Field offset: 0x30
		public float timeForGivePoints; //Field offset: 0x38
		public float maxCapturePoint; //Field offset: 0x3C
		public Vector3 centerPoint; //Field offset: 0x40
		public bool checkWeight; //Field offset: 0x4C
		public string nameMob; //Field offset: 0x50

		public PointSpawnDungeonSettings() { }

	}

	internal class ZoneSpawnDungeonSettings
	{
		public string nameZone; //Field offset: 0x10
		public Vector3 centerPoint; //Field offset: 0x18
		public 丟丌七丒万丈三下丕 typeSpawn; //Field offset: 0x24
		public int maxSpawnFlask; //Field offset: 0x28
		public List<PointSpawnDungeonSettings> listPointSpawnDungeonMob; //Field offset: 0x30

		public ZoneSpawnDungeonSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丁上世丁下丗丁丘丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SpawnDungeonMobeSetting <>4__this; //Field offset: 0x20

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
		public 丁上世丁下丗丁丘丟(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丒业七丙丙一丙丟丁
	{
		public AreaInfo chaseArea; //Field offset: 0x10

		public 丒业七丙丙一丙丟丁() { }

		internal bool 丁丏丏世三丐不丗业(BoxCollider x) { }

	}

	private class 丞丆丐丝一三不丌下
	{
		internal string 丆万丘丑七专丆七且; //Field offset: 0x10
		internal PointSpawnDungeonSettings 丟上下不一业东万上; //Field offset: 0x18
		internal Object[] 业丑丞世丝丟丞丂丕; //Field offset: 0x20

		public 丞丆丐丝一三不丌下() { }

	}

	internal static SpawnDungeonMobeSetting 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	internal static readonly string 丈丐万丅一业丑下丘; //Field offset: 0x8
	private static int 丁三丕东丂业业丂不; //Field offset: 0x10
	[SerializeField]
	private List<ZoneSpawnDungeonSettings> _listSpawnZone; //Field offset: 0x20
	[SerializeField]
	private List<ListZoneSpawnDungeonSettings> _allSettingsListSpawnZone; //Field offset: 0x28
	internal ControllerChangePhotonOwnerAndActivateBotMesh 丙丕丒丒丒丌丆专世; //Field offset: 0x30
	private List<丞丆丐丝一三不丌下> 丒东东三专丄丅丛一; //Field offset: 0x38
	private Coroutine 丐丒丈丙且七世业东; //Field offset: 0x40

	private static SpawnDungeonMobeSetting() { }

	public SpawnDungeonMobeSetting() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void 一万七丕丆且丑丞丝() { }

	[IteratorStateMachine(typeof(丁上世丁下丗丁丘丟))]
	internal IEnumerator 丂丒世七丁下且东丈() { }

	internal static List<ZoneSpawnDungeonSettings> 七丑丂丄万丗且专丏(GameObject 东丂东下丂与下丂与) { }

	private void 丅丘不不丞三丌不丁(FlasksDungeonObject 不七丟上丕东丂丂且) { }

	private void 三三七丈丘丈丁专世() { }

	private void 三与丈世丙丌丒上丂(BotAiController 三专三与丝丏不丏丟) { }

	private void 三东一丙丗丙一丟与(SpawnMobBaseDungeon 上下不且一丗丄丘专) { }

	internal static void 上且丙丈丏丝业上丟(List<ZoneSpawnDungeonSettings> 丞丄丒三东丁丅丟丂, Transform 业万丗丞丑业丄丁丕) { }

	internal void 丒丏业丛专世丛丌丝(string 丙丝丝不专与丌丘万, PointSpawnDungeonSettings 丟上下不一业东万上, Object[] 业丑丞世丝丟丞丂丕) { }

	private void 且专业七丞且丈丟东() { }

	internal void 丕世丝丗万丂丄下三(string 丆万丘丑七专丆七且, int 丒且丅与专丘世不一, int 丞丅丕丞丅丒丏丅丝, ControllerChangePhotonOwnerAndActivateBotMesh 丈下丘丗丑上与丘上, int 丑丅与丏下丑一与东, int 丕且丟丒专上三丙上 = -1) { }

	private void 丘丏丗丟丄东丘万丛(AltarePoint 丞丆丂且丏东丁丕不) { }

	internal void 丘丞丝丝业丕七丗丐() { }

	internal void 业与丘丕七丂丐世丌(int 世丟下丝万丆丂且与) { }

	internal void 丛丆丄世且丟丈东世(List<ZoneSpawnDungeonSettings> 丞丄丒三东丁丅丟丂, ControllerChangePhotonOwnerAndActivateBotMesh 丈下丘丗丑上与丘上, int 东一丄丌丈丄丂丁丘 = -1) { }

	private static void 丟丆下世上专且下一(ZoneSpawnDungeonMobSettings 丏三丟一丅下丆丄丐, GameObject 丟上下不一业东万上, PointSpawnDungeonSettings 世丕丞丙下丑一丙丂, List<BoxCollider> 丝丝丆丅丝丒一丁不) { }

}
