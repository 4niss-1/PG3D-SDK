//Type is in global namespace

public class SafeZonesController : MonoBehaviour
{
	internal struct SafeZoneParameters
	{
		public float radius; //Field offset: 0x0
		public float timeStay; //Field offset: 0x4
		public float timeMove; //Field offset: 0x8
		public float damagePercent; //Field offset: 0xC

		public SafeZoneParameters(float 与丗丄七丛一丅丝丝, float 丞七丐丁丐丈丙丙丝, float 丌丂与万丙七且与丕, float 丌丈东丁丗丑丙丘三) { }

	}

	public struct 东且丘丘丒世万七丄
	{
		internal int 丌丝丞丁丟丈业万丏; //Field offset: 0x0
		internal int 丁丈三业丐三丕丟东; //Field offset: 0x4

	}

	internal const int 丛一丄丞一丘上世丒; //Field offset: 0x0
	private static Dictionary<String, Object> 丅丕业业三三丅且下; //Field offset: 0x0
	public float startZoneRadius; //Field offset: 0x20
	public float startZoneTimeShow; //Field offset: 0x24
	public float startZoneTimeStay; //Field offset: 0x28
	public SafeZoneParameters[] zoneParameters; //Field offset: 0x30
	private MapSafeZone[] 与不七丝丄下丕上丞; //Field offset: 0x38
	private GameObject 万丌丏丒业上七丒丑; //Field offset: 0x40
	private Material 不丆丈丁且丂不与丌; //Field offset: 0x48
	[CompilerGenerated]
	private bool <万丈丆与丕与丂丐丆>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private float <丛丁丕业丌与丏上上>k__BackingField; //Field offset: 0x54
	private float 丗丆丄丒业专上丆专; //Field offset: 0x58
	[CompilerGenerated]
	private float <丆丏丆且不业丞专业>k__BackingField; //Field offset: 0x5C
	internal List<东且丘丘丒世万七丄> 丄丐丅七业三专不丂; //Field offset: 0x60
	[CompilerGenerated]
	private Vector3 <下上与三丌业专业专>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private float <丅东丒下丙不丄丟丛>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private float <专丐东且丏上专业世>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Vector3 <丞丄丂七业丕且丞丑>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private float <丆丄丄丙下丏不丆世>k__BackingField; //Field offset: 0x88

	public private float 丁丈下丄七丄专专丝
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool 与专万丕丁丝一丄丞
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float 丐不丐世丛丄三三且
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector3 丑业丑丒上下且丝丅
	{
		[CompilerGenerated]
		 get { } //Length: 22
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float 专不丘丁丞丗丈下丂
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float 专丑丝丁东世丆丛丄
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float 且七与丐与且丅专丑
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Vector3 业与丂丕丆丅专专三
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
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

	public bool IsInSafeZoneRadius(Vector3 七万丁丞丒丒丘丛万) { }

	public bool IsOutOfCurrentZoneRadius(Vector3 七万丁丞丒丒丘丛万) { }

	public void SelectRandomZones(int 东丅三丙丟丅一丘下) { }

	private void Update() { }

	internal 东且丘丘丒世万七丄 丂丈与万丐一且丒丑() { }

	[CompilerGenerated]
	private void 七丕丞一与丙业丒不(bool 丒丂丐丘丂三丅丐丕) { }

	internal static void 七世业丁一业丁东且(Dictionary<String, Object> 世丗丘业三丙丅丌丝) { }

	[CompilerGenerated]
	private void 丆丄丆丏业丞专上丐(Vector3 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 万上丁丂丛丏业丘丗(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 下三且三丌世丗丝丄(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丒丑一丈丗万丕下不(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丒丕丙丛业一三业与(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 世万丝丒业东丄丆丐(Vector3 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 世专上专万上丗丆丝(float 丒丂丐丘丂三丅丐丕) { }

	private void 丙丏东三丏丞丐与丗() { }

	private void 业一丝丙丝上丑七丘() { }

	private void 丝丈丕丒七业丟七丂() { }

}
