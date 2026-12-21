namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class CurseWeaponComponent : WeaponComponent
{
	[CompilerGenerated]
	private sealed class 丘丂三丏丐东丘丝丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CurseWeaponComponent <>4__this; //Field offset: 0x20
		private float <normalizedTime>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丘丂三丏丐东丘丝丕(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Header("Curse")]
	[SerializeField]
	[Tooltip("How long the curse mark stays on the victim, in seconds.")]
	private float curseTime; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Damage multiplier applied to every subsequent hit on the cursed target while the mark is active.")]
	private float curseDamageMultiplier; //Field offset: 0x5C
	[SerializeField]
	[Tooltip("Index of the visual mark inside PlayerDamageable.cursedMark[] / BaseBot.curseIcon[] / DevDummyController.curseIcon[].")]
	private int curseMarkId; //Field offset: 0x60
	[CompilerGenerated]
	private 专东与丐丛丈丌丏丙 <下与丛丅与丆丏丈丑>k__BackingField; //Field offset: 0x68
	private Coroutine 丑丕丑丅丕丞与专七; //Field offset: 0x70

	public float 一丟一下七东世专业
	{
		 get { } //Length: 6
	}

	public int 不丁丐丄丛丒丅丒万
	{
		 get { } //Length: 4
	}

	internal 专东与丐丛丈丌丏丙 不丛丗东丝丛丝一丗
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public float 专丏丞专世丆丞丛丒
	{
		 get { } //Length: 6
	}

	public CurseWeaponComponent() { }

	public float get_CurseDamageMultiplier() { }

	public int get_CurseMarkId() { }

	public float get_CurseTime() { }

	[IteratorStateMachine(typeof(丘丂三丏丐东丘丝丕))]
	private IEnumerator 七丟丘丙世万丏下丆() { }

	internal float 下东万丗七丈且不丛(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	private void 丐与丕丅丝丂丆丝丈(专东与丐丛丈丌丏丙 丗丛与丝丂丟业上丗, bool 丙丆万一丁且丕丆丌) { }

	internal void 丛三丈丂丛一上丘专(专东与丐丛丈丌丏丙 丗丛与丝丂丟业上丗) { }

	[CompilerGenerated]
	private void 东丘丒丘不且一丐东(专东与丐丛丈丌丏丙 丒丂丐丘丂三丅丐丕) { }

	internal void 丞丄丑丞丗丛丈丏东() { }

	[CompilerGenerated]
	internal 专东与丐丛丈丌丏丙 丟丈丑丒丙丁专七与() { }

}
