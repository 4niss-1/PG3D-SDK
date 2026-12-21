//Type is in global namespace

public class DynamicBoneColliderBase : MonoBehaviour
{
	internal enum 丙丞专丛丗丞一下丗 : int
	{
		Outside = 0,
		Inside = 1,
	}

	internal enum 东丂丁丏专且上丙与 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	[Tooltip("The axis of the capsule's height.")]
	public 东丂丁丏专且上丙与 m_Direction; //Field offset: 0x20
	[Tooltip("The center of the sphere or capsule, in the object's local space.")]
	public Vector3 m_Center; //Field offset: 0x24
	[Tooltip("Constrain bones to outside bound or inside bound.")]
	public 丙丞专丛丗丞一下丗 m_Bound; //Field offset: 0x30
	[CompilerGenerated]
	private int <丕丁丅万东丂丆丏丂>k__BackingField; //Field offset: 0x34

	public int 丒东一丌丐业丄丟下
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DynamicBoneColliderBase() { }

	public override bool Collide(ref Vector3 丟三东丕丌丕丙丟丆, float 东一丝丏丅丅三且丗) { }

	[CompilerGenerated]
	public int get_PrepareFrame() { }

	public override void Prepare() { }

	[CompilerGenerated]
	public void set_PrepareFrame(int 丒丂丐丘丂三丅丐丕) { }

	public override void Start() { }

}
