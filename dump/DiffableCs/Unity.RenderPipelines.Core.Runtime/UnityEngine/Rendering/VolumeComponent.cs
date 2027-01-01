namespace UnityEngine.Rendering;

public class VolumeComponent : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FieldInfo, int> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <FindParameters>b__10_0(FieldInfo t) { }

	}

	public sealed class Indent : PropertyAttribute
	{
		public readonly int relativeAmount; //Field offset: 0x18

		public Indent(int relativeAmount = 1) { }

	}

	public bool active; //Field offset: 0x18
	[CompilerGenerated]
	private string <displayName>k__BackingField; //Field offset: 0x20
	internal VolumeParameter[] parameterList; //Field offset: 0x28
	private ReadOnlyCollection<VolumeParameter> m_ParameterReadOnlyCollection; //Field offset: 0x30

	[Obsolete("Use DisplayInfo attribute to define a display name instead. #from(6000.3)", False)]
	public string displayName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 13
	}

	public ReadOnlyCollection<VolumeParameter> parameters
	{
		 get { } //Length: 140
	}

	public VolumeComponent() { }

	public bool AnyPropertiesIsOverridden() { }

	internal static void FindParameters(object o, List<VolumeParameter> parameters, Func<FieldInfo, bool> filter = null) { }

	[CompilerGenerated]
	public string get_displayName() { }

	public ReadOnlyCollection<VolumeParameter> get_parameters() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Override(VolumeComponent state, float interpFactor) { }

	public void Release() { }

	[CompilerGenerated]
	protected void set_displayName(string value) { }

	public void SetAllOverridesTo(bool state) { }

	internal void SetOverridesTo(IEnumerable<VolumeParameter> enumerable, bool state) { }

}
