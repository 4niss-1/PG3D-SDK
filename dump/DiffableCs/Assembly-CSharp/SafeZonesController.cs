//Type is in global namespace

public class SafeZonesController : MonoBehaviour
{
	public struct SafeZoneParameters
	{
		public float radius; //Field offset: 0x0
		public float timeStay; //Field offset: 0x4
		public float timeMove; //Field offset: 0x8
		public float damagePercent; //Field offset: 0xC

		public SafeZoneParameters(float 万世丈丄丄丈丗丆丐, float 丙万丕丗丙且与丟丁, float 丞丛丟丝一丅丞业丙, float 一丒丘不且世东丒东) { }

	}

	internal struct 三丏七丐与丝世七丏
	{
		internal int 与丁丘丄丆万不丈丄; //Field offset: 0x0
		internal int 丏丑万丒且专与丈丑; //Field offset: 0x4

	}

	internal const int 东丟丙丆不不丏丟上; //Field offset: 0x0
	private static Dictionary<string, object> 丕丟丅万三与三丙且; //Field offset: 0x0
	public float startZoneRadius; //Field offset: 0x20
	public float startZoneTimeShow; //Field offset: 0x24
	public float startZoneTimeStay; //Field offset: 0x28
	public SafeZoneParameters[] zoneParameters; //Field offset: 0x30
	private MapSafeZone[] 丝丑丐世丂丅下丕丐; //Field offset: 0x38
	private GameObject 丕丂丂不且丕丆且丅; //Field offset: 0x40
	private Material 丈丄丄丂丅丒东业丐; //Field offset: 0x48
	[CompilerGenerated]
	private bool <不一丑不丞东丂丁且>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private float <东丟世且丝丐万丝东>k__BackingField; //Field offset: 0x54
	private float 丘丛丕丂与丛丁丕且; //Field offset: 0x58
	[CompilerGenerated]
	private float <与丙丛丐上丅丒下丈>k__BackingField; //Field offset: 0x5C
	internal List<三丏七丐与丝世七丏> 与丝丝万丈丌东丞七; //Field offset: 0x60
	[CompilerGenerated]
	private Vector3 <丙专丘丁丗世丑丈丝>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private float <丁丁三丏下东与丟业>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private float <万上丟丆丕专丐一丁>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Vector3 <丅丈丙丙万且丅丗三>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private float <丕丆万下七丌且丌下>k__BackingField; //Field offset: 0x88

	public Vector3 丂丏东一丘一专业丆
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public float 丂丝丑丈丑万东丑丁
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float 丄七且丝专丆不丏丙
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float 丄不不丕三与与丟一
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public Vector3 上专业且丁丛丏东丘
	{
		[CompilerGenerated]
		 get { } //Length: 22
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool 且不下丑丁丂丄丑下
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float 世东丁丘丘丗丆丄丏
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public float 丝丛下世世专万下丝
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public SafeZonesController() { }

	private void Awake() { }

	[CompilerGenerated]
	public float get_currentZoneDamagePercent() { }

	[CompilerGenerated]
	public Vector3 get_currentZonePosition() { }

	[CompilerGenerated]
	public float get_currentZoneRadius() { }

	[CompilerGenerated]
	public bool get_isCurrentZoneMoves() { }

	[CompilerGenerated]
	public Vector3 get_safeZonePosition() { }

	[CompilerGenerated]
	public float get_safeZoneRadius() { }

	[CompilerGenerated]
	public float get_zoneMoveTimer() { }

	[CompilerGenerated]
	public float get_zoneNextTimer() { }

	public bool IsInSafeZoneRadius(Vector3 丘丘丒下且七下丄丁) { }

	public bool IsOutOfCurrentZoneRadius(Vector3 丘丘丒下且七下丄丁) { }

	public void SelectRandomZones(int 丗丘七丑丞丌丁丆丙) { }

	private void Update() { }

	internal 三丏七丐与丝世七丏 一丛上丌丛下东丁丞() { }

	[CompilerGenerated]
	private void 七丝丟丌上万丁专世(float 丁丗世下七丒丑丏丒) { }

	private void 上丗丑丆丕东丏万丒() { }

	[CompilerGenerated]
	private void 不丒丌丛丅东丙与业(float 丁丗世下七丒丑丏丒) { }

	private void 与丄丅世丌丄丑丐专() { }

	[CompilerGenerated]
	private void 丐七万万丌与丑不三(Vector3 丁丗世下七丒丑丏丒) { }

	private void 丗丆丈万丕专丈丄丗() { }

	[CompilerGenerated]
	private void 世不丏丏三七不丅丆(float 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 世丒丁专丑丄丅上世(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丘丕丆丌丝丝七丞七(float 丁丗世下七丒丑丏丒) { }

	internal static void 业丑下丌丈一东业丑(Dictionary<string, object> 丏七丝丂万业丙丐专) { }

	[CompilerGenerated]
	private void 东丟丗丄丅上丟丞丂(Vector3 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丝丝专丛丂且丒丙丆(float 丁丗世下七丒丑丏丒) { }

}
