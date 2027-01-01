//Type is in global namespace

public class SpawnDungeonMobeSetting : MonoBehaviour
{
	public class AreaInfo
	{
		public Vector3 centerArea; //Field offset: 0x10
		public Vector3 sizeArea; //Field offset: 0x1C

		public AreaInfo() { }

	}

	public class ListZoneSpawnDungeonSettings
	{
		public List<ZoneSpawnDungeonSettings> listZoneSpawn; //Field offset: 0x10

		public ListZoneSpawnDungeonSettings() { }

	}

	public class PointSpawnDungeonSettings
	{
		public 专丝业丅不东丕丂三 typeSpawnDungeonTask; //Field offset: 0x10
		public 下丌下丟一丘丗业丐 typeComplaexity; //Field offset: 0x14
		public List<AreaInfo> chaseListArea; //Field offset: 0x18
		public List<AreaInfo> patrolListArea; //Field offset: 0x20
		public float radiusCaptured; //Field offset: 0x28
		public List<float> pointForPlayer; //Field offset: 0x30
		public float timeForGivePoints; //Field offset: 0x38
		public float maxCapturePoint; //Field offset: 0x3C
		public Vector3 centerPoint; //Field offset: 0x40
		public bool checkWeight; //Field offset: 0x4C
		public string nameMob; //Field offset: 0x50

		public PointSpawnDungeonSettings() { }

	}

	public class ZoneSpawnDungeonSettings
	{
		public string nameZone; //Field offset: 0x10
		public Vector3 centerPoint; //Field offset: 0x18
		public 专丝业丅不东丕丂三 typeSpawn; //Field offset: 0x24
		public int maxSpawnFlask; //Field offset: 0x28
		public List<PointSpawnDungeonSettings> listPointSpawnDungeonMob; //Field offset: 0x30

		public ZoneSpawnDungeonSettings() { }

	}

	[CompilerGenerated]
	private sealed class 三丑丂下丆与丞丄丙 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SpawnDungeonMobeSetting <>4__this; //Field offset: 0x20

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
		public 三丑丂下丆与丞丄丙(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 三丘丞丁丅业丁与丂
	{
		public AreaInfo chaseArea; //Field offset: 0x10

		public 三丘丞丁丅业丁与丂() { }

		internal bool 与一三丟上丘丆下丐(BoxCollider x) { }

	}

	private class 专丐丂丄丂一上与一
	{
		internal string 丐丆不丞丕东丂不一; //Field offset: 0x10
		internal PointSpawnDungeonSettings 业上丘丏丕不下上丆; //Field offset: 0x18
		internal object[] 七上业丄丙七三丏下; //Field offset: 0x20

		public 专丐丂丄丂一上与一() { }

	}

	internal static SpawnDungeonMobeSetting 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	internal static readonly string 丈专下丝专丞丐丈丝; //Field offset: 0x8
	private static int 东与业丐丛丑下丙专; //Field offset: 0x10
	[SerializeField]
	private List<ZoneSpawnDungeonSettings> _listSpawnZone; //Field offset: 0x20
	[SerializeField]
	private List<ListZoneSpawnDungeonSettings> _allSettingsListSpawnZone; //Field offset: 0x28
	internal ControllerChangePhotonOwnerAndActivateBotMesh 丞丘丝丂丑丄业三万; //Field offset: 0x30
	private List<专丐丂丄丂一上与一> 丑专丗丞丞丒上丞丙; //Field offset: 0x38
	private Coroutine 丁且丁且丄丄丄丛丅; //Field offset: 0x40

	private static SpawnDungeonMobeSetting() { }

	public SpawnDungeonMobeSetting() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void 一三一三上下与丁丞() { }

	internal static void 丁丄丏业丏与丒丄东(List<ZoneSpawnDungeonSettings> 丕丒丏万一丒上且丄, Transform 丞世丂丛不下世丄丂) { }

	private void 丄丕业不东丏丞丛与(FlasksDungeonObject 万丗丙丄丅一丝丂丅) { }

	[IteratorStateMachine(typeof(三丑丂下丆与丞丄丙))]
	internal IEnumerator 丄丞东丑丌与三丛丞() { }

	internal void 丈专丗丄丙与丏丞上(string 丛丗上丙丅丂丐丗丕, PointSpawnDungeonSettings 业上丘丏丕不下上丆, object[] 七上业丄丙七三丏下) { }

	private void 三丆丌丂丕丂丘专丛(AltarePoint 丛一丐三业专一丝与) { }

	private static void 上丒丅专丌业七丛丏(ZoneSpawnDungeonMobSettings 万丕一丕业丆万丟东, GameObject 业上丘丏丕不下上丆, PointSpawnDungeonSettings 丄七丘下丑丞且丏丅, List<BoxCollider> 丒丂丙专且丞丂丕丘) { }

	private void 上丒丗丝上丟丛万三() { }

	private void 上丛丟三下丐丗下丏() { }

	internal void 下丟丟上丄且东丂丂(int 丘丙丝与专丆东丞丘) { }

	internal void 丌丘专丂东丟丑丏万(List<ZoneSpawnDungeonSettings> 丕丒丏万一丒上且丄, ControllerChangePhotonOwnerAndActivateBotMesh 丛丙丘丒一专三丟东, int 丒丞丁丟丙丗丑三不 = -1) { }

	private void 丏七丂丁丞丁东万丏(SpawnMobBaseDungeon 丌三丞七丐丕丙不丐) { }

	internal static List<ZoneSpawnDungeonSettings> 丑丅丏丏丗丁丁一三(GameObject 七丙丛丕丘七且丒不) { }

	internal void 丑万丙上丞专丆丙丆() { }

	private void 丗且丞丕七且丁丕专(BotAiController 丐丑七丘丞丂三三丞) { }

	internal void 丟丒丏万世且一丈丛(string 丐丆不丞丕东丂不一, int 世世丛三一丛东丄丛, int 丅丆且丈与丕丘丘丁, ControllerChangePhotonOwnerAndActivateBotMesh 丛丙丘丒一专三丟东, int 万业七丐丝丌丝丑七, int 丞七上丛丛上上丈七 = -1) { }

}
