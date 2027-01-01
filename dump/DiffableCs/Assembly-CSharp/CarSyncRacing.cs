//Type is in global namespace

internal class CarSyncRacing : VTableHolder, 业丐丌专七丞丙丘丌
{
	private bool 万与丅一一丈一七丕; //Field offset: 0x30
	[SerializeField]
	private VehicleEngine m_car; //Field offset: 0x38
	[SerializeField]
	private Transform m_Transorm; //Field offset: 0x40
	private Vector3 丏丆下三世世一不丞; //Field offset: 0x48
	private Vector3 丄丐世下丒与世丅万; //Field offset: 0x54
	public PhotonView photonView; //Field offset: 0x60
	private Vector3 一一丛与丝丝丅丞丏; //Field offset: 0x68
	private Quaternion 不专且丕三丏丏丟专; //Field offset: 0x74
	private float 上专丒丙丌丂万丁一; //Field offset: 0x84
	internal bool 丐丂业专丗上万丟丆; //Field offset: 0x88
	[SerializeField]
	private VehicleController vehicleController; //Field offset: 0x90
	public float correctionCoefVelocity; //Field offset: 0x98
	public float carSpeedCorrection; //Field offset: 0x9C
	public float correctionTime; //Field offset: 0xA0

	internal CarSyncRacing() { }

	private void Awake() { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	internal void OnPhotonSerializeView(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	private void 丌上东不丅丝与与下(Vector3 丒丄与东丄丏丝丙丏, Vector3 丆丐万丐世与丟丂丈, Quaternion 丌万丄上丛丐丙丌业, bool 一丛一且丙丛三丁万) { }

}
