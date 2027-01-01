namespace Rilisoft;

public class TargetPositionMonitor : MonoBehaviour
{
	private readonly List<Vector3> 丛丐丄万丞与丑七上; //Field offset: 0x20
	private float 丂丞七丟东丁丙上丅; //Field offset: 0x28
	private int 丞丏三且下丒丂丈七; //Field offset: 0x2C
	[CompilerGenerated]
	private float <丂丙一业丅丗丟丄丕>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <丁丕东专丄业丁世丂>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <丙丐与丈丈下世一业>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Func<Vector3> <与丙丆业与丝丗不上>k__BackingField; //Field offset: 0x40

	public float 不丘丆下丙丐丌丗不
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float 丒丆丏业丛丘丒世世
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public Func<Vector3> 丒丆东丞上下下万丟
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool 丘世业专下与丞丒丒
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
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

	public void StartMonitoring(Func<Vector3> 丐丂丏丟丘不丁丛且, float 且业丐丒丒丞丈上世 = 0.1, float 丟丑丕业万上与专下 = 0.1) { }

	public void StopMonitoring() { }

	private void Update() { }

	[CompilerGenerated]
	private void 上不万丗丘丆丏世七(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 上丗丕丈丄业丙且丐(Func<Vector3> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丌且丈丌不丕丈丞丆(float 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 业丏丄丛丄上丏丙丒(float 丁丗世下七丒丑丏丒) { }

}
