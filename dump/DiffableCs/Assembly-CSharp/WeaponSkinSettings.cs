//Type is in global namespace

[CreateAssetMenu(fileName = "WeaponSkinSettings", menuName = "Rilisoft/SO/Weapon Skin Settings")]
public class WeaponSkinSettings : ScriptableObject
{
	[CompilerGenerated]
	private sealed class 丌且丘丑丛丙丘丄万 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public WeaponSkinSettings <>4__this; //Field offset: 0x28
		private Enumerator<string> <>7__wrap1; //Field offset: 0x30

		private string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public 丌且丘丑丛丙丘丄万(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[FormerlySerializedAs("materialNames_GENERATED")]
	[SerializeField]
	private List<string> materialPaths; //Field offset: 0x18
	[Header("Скин представляет собой отдельный префаб")]
	public bool IsAnotherWeapon; //Field offset: 0x20
	public string nameLocalizationKey; //Field offset: 0x28
	[SerializeField]
	private string skinBackgroundTexturePath; //Field offset: 0x30
	private string _name; //Field offset: 0x38
	private string _weaponPrefabName; //Field offset: 0x40
	private string _skinName; //Field offset: 0x48
	private string _weaponTag; //Field offset: 0x50
	private int _weaponIndex; //Field offset: 0x58

	internal bool AvailableForPurchase
	{
		 get { } //Length: 176
	}

	public bool IsDefault
	{
		 get { } //Length: 186
	}

	internal 丛三丌丆业丝上丟丒 ItemWeapon
	{
		 get { } //Length: 233
	}

	internal string Name
	{
		 get { } //Length: 63
	}

	internal 丕万丑丗丏丟万东丟 PurchasePrice
	{
		 get { } //Length: 325
	}

	internal ItemRarity Rarity
	{
		 get { } //Length: 191
	}

	internal int SkinIndex
	{
		 get { } //Length: 57
	}

	public string SkinName
	{
		 get { } //Length: 124
	}

	internal int WeaponIndex
	{
		 get { } //Length: 133
	}

	public string WeaponPrefabName
	{
		 get { } //Length: 124
	}

	internal string WeaponTag
	{
		 get { } //Length: 208
	}

	public WeaponSkinSettings() { }

	internal bool get_AvailableForPurchase() { }

	public bool get_IsDefault() { }

	internal 丛三丌丆业丝上丟丒 get_ItemWeapon() { }

	internal string get_Name() { }

	internal 丕万丑丗丏丟万东丟 get_PurchasePrice() { }

	internal ItemRarity get_Rarity() { }

	internal int get_SkinIndex() { }

	public string get_SkinName() { }

	internal int get_WeaponIndex() { }

	public string get_WeaponPrefabName() { }

	internal string get_WeaponTag() { }

	internal static ItemRarity 一且丑丟三丌东丈上(string 下东丈世东丅丐丄下) { }

	internal GameObject 七丆丘且丛东专丑七() { }

	internal static bool 丅丙丂不三上丕丝丘(string 下东丈世东丅丐丄下) { }

	internal static 丛三丌丆业丝上丟丒 丈丗丑丆丑丏丞丏丕(string 下东丈世东丅丐丄下) { }

	internal static bool 丈东丛丏丅下丈一东(string 下东丈世东丅丐丄下) { }

	internal static 丕万丑丗丏丟万东丟 三上丏东丁上丈丄丁(string 下东丈世东丅丐丄下) { }

	internal Texture 上下丛世丗与丈上与() { }

	internal static int 下一丐不丄万丐东七(string 下东丈世东丅丐丄下) { }

	internal List<Material> 丑丘丌丙丌丛丕丁七() { }

	private void 且丞上丐丟丐丈专丏() { }

	[IteratorStateMachine(typeof(丌且丘丑丛丙丘丄万))]
	internal IEnumerable<string> 丙东丈上丘与丙丌丂() { }

	internal string 丝丟丐丁专七七与丈() { }

}
