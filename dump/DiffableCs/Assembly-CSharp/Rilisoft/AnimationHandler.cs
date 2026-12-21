namespace Rilisoft;

public class AnimationHandler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 一丆丞丁业丗丈丆专
	{
		public string clipName; //Field offset: 0x10

		public 一丆丞丁业丗丈丆专() { }

		internal bool 丑万专且与且丘丒上(AnimationClip x) { }

	}

	[CompilerGenerated]
	private sealed class 丅业丈丞丁丗丗万丅
	{
		public string animName; //Field offset: 0x10

		public 丅业丈丞丁丗丗万丅() { }

		internal bool 世丐业万丞丄丞丒丏(AnimationClip c) { }

	}

	[CompilerGenerated]
	private sealed class 三一丟丗业丐丑丒丐
	{
		public string animationName; //Field offset: 0x10
		public 世且丕丕与丕下且丂 toState; //Field offset: 0x18
		public Action callback; //Field offset: 0x20

		public 三一丟丗业丐丑丒丐() { }

		internal bool 与丙丄丈万丙丒三丆(丏丁丛东丄丁业丌丁 s) { }

	}

	private class 丏丁丛东丄丁业丌丁
	{
		public string 丘丄丈丌丁与丗丈丛; //Field offset: 0x10
		public Action 专不业丘万万下丅丕; //Field offset: 0x18
		public bool 丈且丌东下七一丂一; //Field offset: 0x20
		public 世且丕丕与丕下且丂 丙丈丗丁丁丌专丑丝; //Field offset: 0x24

		public 丏丁丛东丄丁业丌丁() { }

	}

	internal enum 世且丕丕与丕下且丂 : int
	{
		Started = 0,
		Finished = 1,
		Custom1 = 2,
	}

	private List<丏丁丛东丄丁业丌丁> 世东业三世丝世专丂; //Field offset: 0x20
	private List<丏丁丛东丄丁业丌丁> 且丁与丗丒丏丏丞丕; //Field offset: 0x28
	private List<AnimationClip> 与不丕丅且不丈丑与; //Field offset: 0x30
	[CompilerGenerated]
	private Action<String, 世且丕丕与丕下且丂> 一丙且丛丝丒不下且; //Field offset: 0x38

	public event Action<String, 世且丕丕与丕下且丂> 一丙且丛丝丒不下且
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public AnimationHandler() { }

	[CompilerGenerated]
	public void add_OnAnimationEvent(Action<String, 世且丕丕与丕下且丂> 丒丂丐丘丂三丅丐丕) { }

	public void AddEventToClip(string 丌丕丁丒不丁一丕上, float 丈丛与丑丕万丌丐丏, string 丗丛下一七丛丏东丐, string 上丅丒丏一不丈不不) { }

	public bool AnimationIsExists(string 业丆丂丐丐丁丂丙专) { }

	private void Awake() { }

	private void CustomCall(string animName_param) { }

	private void Finished(string animationName) { }

	[CompilerGenerated]
	public void remove_OnAnimationEvent(Action<String, 世且丕丕与丕下且丂> 丒丂丐丘丂三丅丐丕) { }

	private void Started(string animationName) { }

	public void SubscribeTo(string 一丈丈丘三三丅丁丑, 世且丕丕与丕下且丂 七丁丟丄专万丆上万, bool 丕三丈不丏丈丆丘丙, Action 与丅丞专丆丈丄且丞) { }

	public void Unsubscribe(string 一丈丈丘三三丅丁丑, 世且丕丕与丕下且丂 七丁丟丄专万丆上万, Action 与丅丞专丆丈丄且丞) { }

	private void 丝丈世丞丂丙东丞上(string 一丈丈丘三三丅丁丑, 世且丕丕与丕下且丂 且专丆丑与丂丟不与) { }

}
