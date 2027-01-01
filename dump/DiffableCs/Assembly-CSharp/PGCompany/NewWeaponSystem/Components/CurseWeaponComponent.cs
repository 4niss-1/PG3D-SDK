namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class CurseWeaponComponent : WeaponComponent
{
	[CompilerGenerated]
	private sealed class 丙丌东丌丐丗丞世万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CurseWeaponComponent <>4__this; //Field offset: 0x20
		private float <normalizedTime>5__2; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丙丌东丌丐丗丞世万(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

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
	private 丙丁丒丆万丕丝丕丞 <丘丌七丈东丒丌丗业>k__BackingField; //Field offset: 0x68
	private Coroutine 业丛东丄丁七丂丘与; //Field offset: 0x70

	public int 下丘上丗专丌丌与丝
	{
		 get { } //Length: 4
	}

	public float 下丞七丒丛丙丝不与
	{
		 get { } //Length: 6
	}

	public float 与丆丌七丅丒丄丗东
	{
		 get { } //Length: 6
	}

	internal 丙丁丒丆万丕丝丕丞 丕丌丑丞丛三七丁业
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CurseWeaponComponent() { }

	public float get_CurseDamageMultiplier() { }

	public int get_CurseMarkId() { }

	public float get_CurseTime() { }

	internal void 丂丈三丏不且万丛丅(丙丁丒丆万丕丝丕丞 世丐不世不东万丘丈) { }

	internal void 丄与专专丄丆世丞专() { }

	[IteratorStateMachine(typeof(丙丌东丌丐丗丞世万))]
	private IEnumerator 丄丐且丌世丘世丐专() { }

	private void 三丗丘丄三丙丈丝专(丙丁丒丆万丕丝丕丞 世丐不世不东万丘丈, bool 丁丒与丏七七丛下丝) { }

	[CompilerGenerated]
	private void 不世丒丞丛丘丒万丗(丙丁丒丆万丕丝丕丞 丁丗世下七丒丑丏丒) { }

	internal float 业丅东丛丙丑七丐丌(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	[CompilerGenerated]
	internal 丙丁丒丆万丕丝丕丞 东世丏上丂丞丕业丞() { }

}
