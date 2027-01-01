//Type is in global namespace

public abstract class TransportEngineBase : PGBehaviour
{
	public bool extrapolationSync; //Field offset: 0x50
	public float TouchDeadZone; //Field offset: 0x54
	public float TouchLerpV; //Field offset: 0x58
	public float TouchLerpH; //Field offset: 0x5C
	protected int 丝丅万丒丛丁丟丒丝; //Field offset: 0x60
	protected float 丆上丄一专业丄丁与; //Field offset: 0x64
	protected PhotonView 世丙丈丕丑丙下上丙; //Field offset: 0x68

	internal virtual float 丁万丙丆丅与万丅一
	{
		 get { } //Length: 243
	}

	internal abstract float 丒丕丛业业丁丏丈丗
	{
		 get { } //Length: 0
	}

	protected TransportEngineBase() { }

	protected virtual void Awake() { }

	internal virtual float 三世万万一丞世业万() { }

	internal abstract float 丗丒上丑下丄丒丐丟() { }

}
