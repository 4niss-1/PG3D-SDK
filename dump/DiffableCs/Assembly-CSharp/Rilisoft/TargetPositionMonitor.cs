namespace Rilisoft;

public class TargetPositionMonitor : MonoBehaviour
{
	private readonly List<Vector3> 且丂一丄世丂丏下万; //Field offset: 0x20
	private float 丗丑丅七丂丁与丛丑; //Field offset: 0x28
	private int 丁丈业丟万丁下下丘; //Field offset: 0x2C
	[CompilerGenerated]
	private float <丟东世与业丈东丘丁>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <业业下丈丝丛丆丞三>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <丛七丟业丛东世与与>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Func<Vector3> <专丝丄与丂丒且世丗>k__BackingField; //Field offset: 0x40

	public private bool 万丗丐丞丗东丝丈万
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Func<Vector3> 下一丐与丁丞丛丛丙
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float 丏丌丑丛万丏上一丙
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float 丛丘丘下业下丝丙丝
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public TargetPositionMonitor() { }

	[CompilerGenerated]
	public float get_CheckInterval() { }

	[CompilerGenerated]
	public bool get_Enabled() { }

	[CompilerGenerated]
	public float get_MinDistance() { }

	[CompilerGenerated]
	public Func<Vector3> get_TargetPositionGetter() { }

	public Vector3 GetCurrentPoint() { }

	public Vector3 GetNextPoint() { }

	public bool HasNextPoint() { }

	public void Reset() { }

	public void StartMonitoring(Func<Vector3> 三丂专丙业业丘业世, float 丆丙丑丄东不上丈丅 = 0.1, float 与丗丟七丌丝世与丕 = 0.1) { }

	public void StopMonitoring() { }

	private void Update() { }

	[CompilerGenerated]
	private void 丁七丟丒专丁丈万丐(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丏丆上下丘不丙一一(Func<Vector3> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丏不七丙丞不丈丛业(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 专丟丐丕世丐下一丆(float 丒丂丐丘丂三丅丐丕) { }

}
