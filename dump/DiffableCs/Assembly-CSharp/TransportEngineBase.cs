//Type is in global namespace

public abstract class TransportEngineBase : PGBehaviour
{
	public bool extrapolationSync; //Field offset: 0x50
	public float TouchDeadZone; //Field offset: 0x54
	public float TouchLerpV; //Field offset: 0x58
	public float TouchLerpH; //Field offset: 0x5C
	protected int 三东七丏丙丗且丂业; //Field offset: 0x60
	protected float 丅丞丟业丏丗丏丄丞; //Field offset: 0x64
	protected PhotonView 丁且丄丐上专上丒丒; //Field offset: 0x68

	internal override float 丛丅丕三与业丆丞丁
	{
		internal get { } //Length: 126
	}

	internal abstract float 丞丐丝丑东世丂丘丌
	{
		internal get { } //Length: 0
	}

	protected TransportEngineBase() { }

	protected override void Awake() { }

	internal abstract float 丟丄上丑万丆专丝丂() { }

	internal override float 丟丟万丆丘丈且万丒() { }

}
