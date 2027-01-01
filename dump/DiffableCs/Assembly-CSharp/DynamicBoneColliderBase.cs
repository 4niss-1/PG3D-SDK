//Type is in global namespace

public class DynamicBoneColliderBase : MonoBehaviour
{
	public enum 丌丅丒七丏丙丁下丒
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public enum 东丐业世不丝丙丒丞
	{
		Outside = 0,
		Inside = 1,
	}

	[Tooltip("The axis of the capsule's height.")]
	public 丌丅丒七丏丙丁下丒 m_Direction; //Field offset: 0x20
	[Tooltip("The center of the sphere or capsule, in the object's local space.")]
	public Vector3 m_Center; //Field offset: 0x24
	[Tooltip("Constrain bones to outside bound or inside bound.")]
	public 东丐业世不丝丙丒丞 m_Bound; //Field offset: 0x30
	[CompilerGenerated]
	private int <丆丈丏丈丙丛丝丝丅>k__BackingField; //Field offset: 0x34

	public int 丐丙丁七丆丈丌丑下
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DynamicBoneColliderBase() { }

	public virtual bool Collide(ref Vector3 丈丆业丒丄一三丝丌, float 一丕丝丄且丂丆三丞) { }

	[CompilerGenerated]
	public int get_PrepareFrame() { }

	public virtual void Prepare() { }

	[CompilerGenerated]
	public void set_PrepareFrame(int 丁丗世下七丒丑丏丒) { }

	public virtual void Start() { }

}
