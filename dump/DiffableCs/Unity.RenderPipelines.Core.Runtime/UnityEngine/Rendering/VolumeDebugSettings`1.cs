namespace UnityEngine.Rendering;

[Obsolete("This is not longer supported Please use DebugDisplaySettingsVolume. #from(6000.2)")]
public abstract class VolumeDebugSettings`1 : IVolumeDebugSettings
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<Volume, bool> <>9__34_0; //Field offset: 0x0
		public static Func<FieldInfo, bool> <>9__36_0; //Field offset: 0x0
		public static Func<Type, bool> <>9__43_0; //Field offset: 0x0
		public static Func<Type, bool> <>9__43_1; //Field offset: 0x0
		public static Func<Type, string> <>9__43_2; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <get_componentTypes>b__43_0(Type t) { }

		internal bool <get_componentTypes>b__43_1(Type t) { }

		internal string <get_componentTypes>b__43_2(Type t) { }

		internal bool <GetStates>b__36_0(FieldInfo t) { }

		internal bool <GetVolumes>b__34_0(Volume v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public Type value; //Field offset: 0x0

		public <>c__DisplayClass22_0() { }

		internal bool <set_selectedComponentType>b__0(ValueTuple<string, Type> t) { }

	}

	private static List<Type> s_ComponentTypes; //Field offset: 0x0
	[CompilerGenerated]
	private static List<T> <additionalCameraDatas>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <selectedComponent>k__BackingField; //Field offset: 0x0
	protected int m_SelectedCameraIndex; //Field offset: 0x0
	private Camera[] m_CamerasArray; //Field offset: 0x0
	private List<Camera> m_Cameras; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Type <targetRenderPipeline>k__BackingField; //Field offset: 0x0
	private float[] weights; //Field offset: 0x0
	private Volume[] volumes; //Field offset: 0x0
	private VolumeParameter[,] savedStates; //Field offset: 0x0

	[Obsolete("Cameras are auto registered/unregistered, use property cameras #from(2022.2)")]
	protected static List<T> additionalCameraDatas
	{
		[CompilerGenerated]
		 get { } //Length: 161
		[CompilerGenerated]
		private set { } //Length: 229
	}

	public IEnumerable<Camera> cameras
	{
		 get { } //Length: 560
	}

	[Obsolete("Please use volumeComponentsPathAndType instead, and get the second element of the tuple #from(2022.2)")]
	public static List<Type> componentTypes
	{
		 get { } //Length: 2143
	}

	public Camera selectedCamera
	{
		 get { } //Length: 170
	}

	public int selectedCameraIndex
	{
		 get { } //Length: 166
		 set { } //Length: 159
	}

	public abstract LayerMask selectedCameraLayerMask
	{
		 get { } //Length: 0
	}

	public abstract Vector3 selectedCameraPosition
	{
		 get { } //Length: 0
	}

	public abstract VolumeStack selectedCameraVolumeStack
	{
		 get { } //Length: 0
	}

	public int selectedComponent
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Type selectedComponentType
	{
		 get { } //Length: 139
		 set { } //Length: 299
	}

	[Obsolete("This property is obsolete and kept only for not breaking user code. VolumeDebugSettings will use current pipeline when it needs to gather volume component types and paths. #from(2023.2)")]
	public virtual Type targetRenderPipeline
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<ValueTuple<string, Type>> volumeComponentsPathAndType
	{
		 get { } //Length: 134
	}

	private static VolumeDebugSettings`1() { }

	protected VolumeDebugSettings`1() { }

	private bool ChangedStates(VolumeParameter[,] newStates) { }

	[Obsolete("Please use componentPathAndType instead, and get the first element of the tuple #from(2022.2)")]
	public static string ComponentDisplayName(Type component) { }

	private float ComputeWeight(Volume volume, Vector3 triggerPos) { }

	[CompilerGenerated]
	protected static List<T> get_additionalCameraDatas() { }

	public IEnumerable<Camera> get_cameras() { }

	public static List<Type> get_componentTypes() { }

	public Camera get_selectedCamera() { }

	public int get_selectedCameraIndex() { }

	public abstract LayerMask get_selectedCameraLayerMask() { }

	public abstract Vector3 get_selectedCameraPosition() { }

	public abstract VolumeStack get_selectedCameraVolumeStack() { }

	[CompilerGenerated]
	public int get_selectedComponent() { }

	public Type get_selectedComponentType() { }

	[CompilerGenerated]
	public virtual Type get_targetRenderPipeline() { }

	public List<ValueTuple<string, Type>> get_volumeComponentsPathAndType() { }

	internal VolumeParameter GetParameter(FieldInfo field) { }

	internal VolumeParameter GetParameter(VolumeComponent component, FieldInfo field) { }

	internal VolumeParameter GetParameter(Volume volume, FieldInfo field) { }

	private VolumeParameter[,] GetStates() { }

	public Volume[] GetVolumes() { }

	public float GetVolumeWeight(Volume volume) { }

	public bool RefreshVolumes(Volume[] newVolumes) { }

	[Obsolete("Cameras are auto registered/unregistered #from(2022.2)")]
	public static void RegisterCamera(T additionalCamera) { }

	[CompilerGenerated]
	private static void set_additionalCameraDatas(List<T> value) { }

	public void set_selectedCameraIndex(int value) { }

	[CompilerGenerated]
	public void set_selectedComponent(int value) { }

	public void set_selectedComponentType(Type value) { }

	[Obsolete("Cameras are auto registered/unregistered #from(2022.2)")]
	public static void UnRegisterCamera(T additionalCamera) { }

	public bool VolumeHasInfluence(Volume volume) { }

}
