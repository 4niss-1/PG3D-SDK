//Type is in global namespace

public class TankObject : TrainObject
{
	[CompilerGenerated]
	private sealed class 丅丈上丒丕丞丐丕且
	{
		public int placeId; //Field offset: 0x10

		public 丅丈上丒丕丞丐丕且() { }

		internal bool 丐丂下万一丅丞丈丂(ClanTankTurretPoint x) { }

	}

	[CompilerGenerated]
	private sealed class 与丌丗一丑丞下丂世
	{
		public int placeId; //Field offset: 0x10

		public 与丌丗一丑丞下丂世() { }

		internal bool 下三业专三丕且丘东(ClanTankMaterialChangePoint x) { }

	}

	[SerializeField]
	internal Transform healthPoint; //Field offset: 0xB8
	private bool 业丆丂丑丏万丛不丕; //Field offset: 0xC0
	private float 丒丘丘丛丄丙丈七丘; //Field offset: 0xC4
	private float 丘丌丈丙丟一不与与; //Field offset: 0xC8
	public GameObject explosionObject; //Field offset: 0xD0
	public GameObject radiusIndication; //Field offset: 0xD8
	[SerializeField]
	internal float indicatorAlpha; //Field offset: 0xE0
	[SerializeField]
	internal MeshRenderer indicatorMeshRenderer; //Field offset: 0xE8
	[SerializeField]
	internal ClanTankTowerHolder towerHolder; //Field offset: 0xF0
	[SerializeField]
	internal List<ClanTankTurretPoint> turretPoints; //Field offset: 0xF8
	[SerializeField]
	internal List<ClanTankMaterialChangePoint> materialPoints; //Field offset: 0x100
	public Material trackMaterial; //Field offset: 0x108
	public float trackSpeed; //Field offset: 0x110
	private bool 东丛丟专丆丘丌丙丁; //Field offset: 0x114
	private float 丅专三丆丈丄丆与七; //Field offset: 0x118
	private bool 专且丞丈丌丝万丏丁; //Field offset: 0x11C

	public TankObject() { }

	public ClanTankMaterialChangePoint GetMaterialChangePointByPlaceId(int 与一东专丐丑七不丟) { }

	private void OnDestroy() { }

	public void SetRadiusIndicatorColor(Color 丌上丈丌东上丟丟专) { }

	protected override void 丄丁东不上一丞东丛() { }

	protected override void 丌丑七丙丒业世丝丛(TramPath 业上丘丏丕不下上丆) { }

	internal void 与丌丐丌且东且丗与() { }

	internal ClanTankTurretPoint 丏丙丏丗丐丁世丌丕(int 与一东专丐丑七不丟) { }

	private void 丐丅丂上丝丝且不且(string 丄七丏丝万万丈三且, float 丐业丁丞不丕且与七) { }

	protected override void 丗下专丟丅丘丑与下(TramPath 业上丘丏丕不下上丆) { }

	private void 且专丆丅万丆业下丈() { }

	protected override void 世丗丆丏丝丙丑丞丙() { }

	private void 丘丑丆世丝丏丗专丐() { }

	protected override void 丟丛丏万丕丂丐下业() { }

	protected override void 丟丟丐丁丏专丌一丅(float 一一业上业丗丗世丟) { }

}
