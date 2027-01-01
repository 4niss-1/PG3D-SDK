namespace Rilisoft;

public class AnimationHandler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 三丝丑上下一丘丒丈
	{
		public string clipName; //Field offset: 0x10

		public 三丝丑上下一丘丒丈() { }

		internal bool 丈丁丝丄七丒丐丙丟(AnimationClip x) { }

	}

	[CompilerGenerated]
	private sealed class 丒一丁万万丐丟丕丟
	{
		public string animationName; //Field offset: 0x10
		public 专不万丑且丐且丛一 toState; //Field offset: 0x18
		public Action callback; //Field offset: 0x20

		public 丒一丁万万丐丟丕丟() { }

		internal bool 丈丘世丞丁丞万世东(丒丛丅一丝不丁丝丏 s) { }

	}

	private class 丒丛丅一丝不丁丝丏
	{
		public string 上丙丞丒丏与丁且丙; //Field offset: 0x10
		public Action 丞丙丆且丁东七丛七; //Field offset: 0x18
		public bool 三业丛丈丂丏丏与东; //Field offset: 0x20
		public 专不万丑且丐且丛一 丑丈一丛上丛丙丒丕; //Field offset: 0x24

		public 丒丛丅一丝不丁丝丏() { }

	}

	public enum 专不万丑且丐且丛一
	{
		Started = 0,
		Finished = 1,
		Custom1 = 2,
	}

	[CompilerGenerated]
	private sealed class 专丐三东与丘世下丏
	{
		public string animName; //Field offset: 0x10

		public 专丐三东与丘世下丏() { }

		internal bool 丙丑上丙上丘丙丈丁(AnimationClip c) { }

	}

	private List<丒丛丅一丝不丁丝丏> 丗不丑丟七丙上丈丐; //Field offset: 0x20
	private List<丒丛丅一丝不丁丝丏> 丗丛不丙与丄丆下丝; //Field offset: 0x28
	private List<AnimationClip> 三上丝丟万下丗丘丁; //Field offset: 0x30
	[CompilerGenerated]
	private Action<string, 专不万丑且丐且丛一> 丈七丂丏丝上一专丟; //Field offset: 0x38

	public event Action<string, 专不万丑且丐且丛一> 丈七丂丏丝上一专丟
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public AnimationHandler() { }

	[CompilerGenerated]
	public void add_OnAnimationEvent(Action<string, 专不万丑且丐且丛一> 丁丗世下七丒丑丏丒) { }

	public void AddEventToClip(string 下丅丑丛丝下专且丟, float 丗一丒丟不东业丘丈, string 丙丏丅丟三丙丘丕丑, string 丟丅七下丞丝丈丝丟) { }

	public bool AnimationIsExists(string 丐丅丝丈不丑与丝丗) { }

	private void Awake() { }

	private void CustomCall(string animName_param) { }

	private void Finished(string animationName) { }

	[CompilerGenerated]
	public void remove_OnAnimationEvent(Action<string, 专不万丑且丐且丛一> 丁丗世下七丒丑丏丒) { }

	private void Started(string animationName) { }

	public void SubscribeTo(string 丁与丈丝丕世三丕丈, 专不万丑且丐且丛一 专与与丒且丆丅丛丕, bool 丟东丙丝丝三东丈丙, Action 丈七丅丌业丏丒丑不) { }

	public void Unsubscribe(string 丁与丈丝丕世三丕丈, 专不万丑且丐且丛一 专与与丒且丆丅丛丕, Action 丈七丅丌业丏丒丑不) { }

	private void 且丌东丌不丝丝丆业(string 丁与丈丝丕世三丕丈, 专不万丑且丐且丛一 下上丞丐专三丁三丕) { }

}
