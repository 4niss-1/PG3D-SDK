namespace UnityEngine;

[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
[StaticAccessor("AudioClipBindings", StaticAccessorType::DoubleColon (2))]
public sealed class AudioClip : AudioResource, IAudioGenerator, ICapabilities
{
	public delegate PCMReaderCallback
	{

		public PCMReaderCallback(object object, nint method) { }

		public virtual void Invoke(float[] data) { }

	}

	public delegate PCMSetPositionCallback
	{

		public PCMSetPositionCallback(object object, nint method) { }

		public virtual void Invoke(int position) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PCMReaderCallback m_PCMReaderCallback; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PCMSetPositionCallback m_PCMSetPositionCallback; //Field offset: 0x20

	private event PCMReaderCallback m_PCMReaderCallback
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private event PCMSetPositionCallback m_PCMSetPositionCallback
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool ambisonic
	{
		 get { } //Length: 118
	}

	[NativeProperty("ChannelCount")]
	public int channels
	{
		 get { } //Length: 118
	}

	public int frequency
	{
		 get { } //Length: 118
	}

	[Obsolete("Use AudioClip.loadState instead to get more detailed information about the loading process.")]
	public bool isReadyToPlay
	{
		[NativeName("ReadyToPlay")]
		 get { } //Length: 118
	}

	[NativeProperty("LengthSec")]
	public float length
	{
		 get { } //Length: 118
	}

	public bool loadInBackground
	{
		 get { } //Length: 118
	}

	public AudioDataLoadState loadState
	{
		[NativeMethod(Name = "AudioClipBindings::GetLoadState", HasExplicitThis = True)]
		 get { } //Length: 118
	}

	public AudioClipLoadType loadType
	{
		 get { } //Length: 118
	}

	public bool preloadAudioData
	{
		 get { } //Length: 118
	}

	[NativeProperty("SampleCount")]
	public int samples
	{
		 get { } //Length: 118
	}

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.isFinite
	{
		 get { } //Length: 62
	}

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.isRealtime
	{
		 get { } //Length: 62
	}

	private Nullable<DiscreteTime> UnityEngine.Audio.GeneratorInstance.ICapabilities.length
	{
		 get { } //Length: 62
	}

	private AudioClip() { }

	[CompilerGenerated]
	private void add_m_PCMReaderCallback(PCMReaderCallback value) { }

	[CompilerGenerated]
	private void add_m_PCMSetPositionCallback(PCMSetPositionCallback value) { }

	private static AudioClip Construct_Internal() { }

	private static nint Construct_Internal_Injected() { }

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback) { }

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream) { }

	[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback) { }

	[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, PCMReaderCallback pcmreadercallback) { }

	[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream) { }

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback) { }

	private void CreateUserSound(string name, int lengthSamples, int channels, int frequency, bool stream) { }

	private static void CreateUserSound_Injected(nint _unity_self, ref ManagedSpanWrapper name, int lengthSamples, int channels, int frequency, bool stream) { }

	public bool get_ambisonic() { }

	private static bool get_ambisonic_Injected(nint _unity_self) { }

	public int get_channels() { }

	private static int get_channels_Injected(nint _unity_self) { }

	public int get_frequency() { }

	private static int get_frequency_Injected(nint _unity_self) { }

	[NativeName("ReadyToPlay")]
	public bool get_isReadyToPlay() { }

	private static bool get_isReadyToPlay_Injected(nint _unity_self) { }

	public float get_length() { }

	private static float get_length_Injected(nint _unity_self) { }

	public bool get_loadInBackground() { }

	private static bool get_loadInBackground_Injected(nint _unity_self) { }

	[NativeMethod(Name = "AudioClipBindings::GetLoadState", HasExplicitThis = True)]
	public AudioDataLoadState get_loadState() { }

	private static AudioDataLoadState get_loadState_Injected(nint _unity_self) { }

	public AudioClipLoadType get_loadType() { }

	private static AudioClipLoadType get_loadType_Injected(nint _unity_self) { }

	public bool get_preloadAudioData() { }

	private static bool get_preloadAudioData_Injected(nint _unity_self) { }

	public int get_samples() { }

	private static int get_samples_Injected(nint _unity_self) { }

	public bool GetData(Span<float> data, int offsetSamples) { }

	public bool GetData(float[] data, int offsetSamples) { }

	private static bool GetData(AudioClip clip, Span<float> data, int samplesOffset) { }

	private static bool GetData_Injected(nint clip, ref ManagedSpanWrapper data, int samplesOffset) { }

	private string GetName() { }

	private static void GetName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	[RequiredByNativeCode]
	private void InvokePCMReaderCallback_Internal(float[] data) { }

	[RequiredByNativeCode]
	private void InvokePCMSetPositionCallback_Internal(int position) { }

	public bool LoadAudioData() { }

	private static bool LoadAudioData_Injected(nint _unity_self) { }

	[CompilerGenerated]
	private void remove_m_PCMReaderCallback(PCMReaderCallback value) { }

	[CompilerGenerated]
	private void remove_m_PCMSetPositionCallback(PCMSetPositionCallback value) { }

	public bool SetData(float[] data, int offsetSamples) { }

	public bool SetData(ReadOnlySpan<float> data, int offsetSamples) { }

	private static bool SetData(AudioClip clip, ReadOnlySpan<float> data, int samplesOffset) { }

	private static bool SetData_Injected(nint clip, ref ManagedSpanWrapper data, int samplesOffset) { }

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.get_isFinite() { }

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.get_isRealtime() { }

	private Nullable<DiscreteTime> UnityEngine.Audio.GeneratorInstance.ICapabilities.get_length() { }

	private GeneratorInstance UnityEngine.Audio.IAudioGenerator.CreateInstance(ControlContext context, Nullable<AudioFormat> nestedFormat, CreationParameters parameters) { }

	public bool UnloadAudioData() { }

	private static bool UnloadAudioData_Injected(nint _unity_self) { }

}
