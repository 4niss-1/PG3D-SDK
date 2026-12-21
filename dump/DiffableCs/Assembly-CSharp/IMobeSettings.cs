//Type is in global namespace

public abstract class IMobeSettings : MonoBehaviour
{
	public float speedWalk; //Field offset: 0x20
	public float speedChasing; //Field offset: 0x24
	public float health; //Field offset: 0x28
	public float agroZone; //Field offset: 0x2C
	public float splash; //Field offset: 0x30
	public Vector3 scale; //Field offset: 0x34
	protected float 丐且丑专丝丁三丄不; //Field offset: 0x40

	protected IMobeSettings() { }

	internal abstract void 丄丁一丒一丅业丝丒(string 丆万丘丑七专丆七且) { }

	internal void 丆丄丗且三丈丐丈下(float 丌下东上丒丟不丁丁) { }

	internal abstract float 专丑丑丞丗丑七丈丐(Object[] 丑世丄万且丐丈丘丌) { }

	internal abstract bool 丗与丌丆东不丒不七() { }

}
