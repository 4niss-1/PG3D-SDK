namespace UnityEngine;

[DefaultMember("Item")]
[HelpURL("AnimatorOverrideController")]
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[NativeHeader("Modules/Animation/AnimatorOverrideController.h")]
[UsedByNativeCode]
public class AnimatorOverrideController : RuntimeAnimatorController
{
	internal delegate OnOverrideControllerDirtyCallback
	{

		public OnOverrideControllerDirtyCallback(object object, nint method) { }

		public virtual void Invoke() { }

	}

	internal OnOverrideControllerDirtyCallback OnOverrideControllerDirty; //Field offset: 0x18

	[Obsolete("AnimatorOverrideController.clips property is deprecated. Use AnimatorOverrideController.GetOverrides and AnimatorOverrideController.ApplyOverrides instead.")]
	public AnimationClipPair[] clips
	{
		 get { } //Length: 777
		 set { } //Length: 413
	}

	public AnimationClip Item
	{
		 get { } //Length: 13
		 set { } //Length: 8
	}

	public AnimationClip Item
	{
		 get { } //Length: 219
		 set { } //Length: 242
	}

	public int overridesCount
	{
		[NativeMethod("GetOriginalClipsCount")]
		 get { } //Length: 118
	}

	public RuntimeAnimatorController runtimeAnimatorController
	{
		[NativeMethod("GetAnimatorController")]
		 get { } //Length: 144
		[NativeMethod("SetAnimatorController")]
		 set { } //Length: 186
	}

	public AnimatorOverrideController() { }

	public AnimatorOverrideController(RuntimeAnimatorController controller) { }

	public void ApplyOverrides(IList<KeyValuePair<AnimationClip, AnimationClip>> overrides) { }

	public AnimationClipPair[] get_clips() { }

	public AnimationClip get_Item(string name) { }

	public AnimationClip get_Item(AnimationClip clip) { }

	[NativeMethod("GetOriginalClipsCount")]
	public int get_overridesCount() { }

	private static int get_overridesCount_Injected(nint _unity_self) { }

	[NativeMethod("GetAnimatorController")]
	public RuntimeAnimatorController get_runtimeAnimatorController() { }

	private static nint get_runtimeAnimatorController_Injected(nint _unity_self) { }

	private AnimationClip GetClip(AnimationClip originalClip, bool returnEffectiveClip) { }

	private static nint GetClip_Injected(nint _unity_self, nint originalClip, bool returnEffectiveClip) { }

	private AnimationClip GetOriginalClip(int index) { }

	private static nint GetOriginalClip_Injected(nint _unity_self, int index) { }

	private AnimationClip GetOverrideClip(AnimationClip originalClip) { }

	private static nint GetOverrideClip_Injected(nint _unity_self, nint originalClip) { }

	public void GetOverrides(List<KeyValuePair<AnimationClip, AnimationClip>> overrides) { }

	[FreeFunction("AnimationBindings::CreateAnimatorOverrideController")]
	private static void Internal_Create(AnimatorOverrideController self, RuntimeAnimatorController controller) { }

	private static void Internal_Create_Injected(AnimatorOverrideController self, nint controller) { }

	[NativeMethod("GetClip")]
	private AnimationClip Internal_GetClipByName(string name, bool returnEffectiveClip) { }

	private static nint Internal_GetClipByName_Injected(nint _unity_self, ref ManagedSpanWrapper name, bool returnEffectiveClip) { }

	[NativeMethod("SetClip")]
	private void Internal_SetClipByName(string name, AnimationClip clip) { }

	private static void Internal_SetClipByName_Injected(nint _unity_self, ref ManagedSpanWrapper name, nint clip) { }

	[NativeConditional("UNITY_EDITOR")]
	[RequiredByNativeCode]
	internal static void OnInvalidateOverrideController(AnimatorOverrideController controller) { }

	[NativeConditional("UNITY_EDITOR")]
	internal void PerformOverrideClipListCleanup() { }

	private static void PerformOverrideClipListCleanup_Injected(nint _unity_self) { }

	private void SendNotification() { }

	private static void SendNotification_Injected(nint _unity_self) { }

	public void set_clips(AnimationClipPair[] value) { }

	public void set_Item(AnimationClip clip, AnimationClip value) { }

	public void set_Item(string name, AnimationClip value) { }

	[NativeMethod("SetAnimatorController")]
	public void set_runtimeAnimatorController(RuntimeAnimatorController value) { }

	private static void set_runtimeAnimatorController_Injected(nint _unity_self, nint value) { }

	private void SetClip(AnimationClip originalClip, AnimationClip overrideClip, bool notify) { }

	private static void SetClip_Injected(nint _unity_self, nint originalClip, nint overrideClip, bool notify) { }

}
