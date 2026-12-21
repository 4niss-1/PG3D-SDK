//Type is in global namespace

internal class CarSinc : TransportSyncBase, 丂丘东丈三丏专丈专
{
	private Vector3 丆业上世业丏丒丁丗; //Field offset: 0x40
	[SerializeField]
	private Vector3 deltaVelocity; //Field offset: 0x4C
	[SerializeField]
	private float fraction; //Field offset: 0x58
	private bool 丌丒丐丑丂丝不丅丄; //Field offset: 0x5C
	[SerializeField]
	private Rigidbody m_Body; //Field offset: 0x60
	[SerializeField]
	private VehicleEngine m_car; //Field offset: 0x68
	[SerializeField]
	private Transform m_Transorm; //Field offset: 0x70
	private Vector3 丙与东丌丘七丑丒丂; //Field offset: 0x78
	private Quaternion 丘专丐业业不丐丗丘; //Field offset: 0x84
	private Vector3 世丏丗不丌丒丐丗丗; //Field offset: 0x94
	public PhotonView photonViewStream; //Field offset: 0xA0
	private Vector3 丈万一丗丕专丌丌丑; //Field offset: 0xA8
	private Quaternion 丗丈东丟七三丞丟且; //Field offset: 0xB4
	private float 丐与东丟丛七专世丏; //Field offset: 0xC4
	[SerializeField]
	private VehicleController vehicleController; //Field offset: 0xC8
	private Vector3 丏世丝丒丅丐丐丈不; //Field offset: 0xD0
	private bool 丁丆丐且丒且丆与丛; //Field offset: 0xDC

	internal virtual PhotonView 丕丏丁上丝三丆丞且
	{
		internal get { } //Length: 8
	}

	private bool 丞丕丙万丏丐丅业丆
	{
		private get { } //Length: 3
	}

	internal CarSinc() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	internal void OnPhotonSerializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	public void Update() { }

	private void 丈丟丕丁七丘丅丗丗(Vector3 七万丁丞丒丒丘丛万, Quaternion 专丐丆七丘丗丘丅丛) { }

	private bool 上丐丂丄丛丙丘丄丗() { }

	internal virtual PhotonView 与丟一丆下丑丆专上() { }

	internal virtual void 专丕丂万丆丘丘丌上(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private void 丕不丄且丞丗丛丄业(Vector3 丞丙丑丐一丙丘丌下, Vector3 上下万一丌东丄七且, Quaternion 与七丒一丗专万丗丐, bool 丐不与专上丐与丌丙) { }

}
