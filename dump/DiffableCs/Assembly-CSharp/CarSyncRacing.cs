//Type is in global namespace

internal class CarSyncRacing : VTableHolder, 丂丘东丈三丏专丈专
{
	private bool 丌丒丐丑丂丝不丅丄; //Field offset: 0x30
	[SerializeField]
	private VehicleEngine m_car; //Field offset: 0x38
	[SerializeField]
	private Transform m_Transorm; //Field offset: 0x40
	private Vector3 丙与东丌丘七丑丒丂; //Field offset: 0x48
	private Vector3 世丏丗不丌丒丐丗丗; //Field offset: 0x54
	public PhotonView photonView; //Field offset: 0x60
	private Vector3 丈万一丗丕专丌丌丑; //Field offset: 0x68
	private Quaternion 丗丈东丟七三丞丟且; //Field offset: 0x74
	private float 丆丙丄且丛万丑一丏; //Field offset: 0x84
	internal bool 丝丁丆专丛不丆丐丛; //Field offset: 0x88
	[SerializeField]
	private VehicleController vehicleController; //Field offset: 0x90
	public float correctionCoefVelocity; //Field offset: 0x98
	public float carSpeedCorrection; //Field offset: 0x9C
	public float correctionTime; //Field offset: 0xA0

	internal CarSyncRacing() { }

	private void Awake() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	internal void OnPhotonSerializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	private void 丕不丄且丞丗丛丄业(Vector3 丞丙丑丐一丙丘丌下, Vector3 上下万一丌东丄七且, Quaternion 与七丒一丗专万丗丐, bool 丐不与专上丐与丌丙) { }

}
