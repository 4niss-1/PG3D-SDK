namespace PickUpObjectSystem;

internal class PickUpObject : PGBehaviour, 丐专且世专丗不丅三
{
	private int 万七丅东丙丆丝一一; //Field offset: 0x50
	private bool 丗丌三东业丝丑丅丂; //Field offset: 0x54
	protected WeaponSounds 丐且丑丛丛丕丟丞丙; //Field offset: 0x58
	protected bool 丁丕丐丐丒丂三丅丒; //Field offset: 0x60
	private bool 丒不上丝丝丗专丙下; //Field offset: 0x61
	internal BasePickUpTrigger 丈万丞丐丆七丈与丁; //Field offset: 0x68
	internal List<丝丝丞丈丑业万丝世> 且上七东上丗七丏丝; //Field offset: 0x70
	protected 丛丐下下世上丑丅丌 丝丐丞世七不丌下丅; //Field offset: 0x78

	internal 丛丐下下世上丑丅丌 七丈丂且丛专丂丕三
	{
		 get { } //Length: 5
	}

	internal int 丏丅上丄东与业上丟
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool 丑丌丞丝丐三丞丅丄
	{
		 get { } //Length: 5
	}

	public 丙丕丆丑丘七不三专 且丆丘丞丗丙丂丙丙
	{
		 get { } //Length: 27
	}

	public PickUpObject() { }

	public virtual void AddToPlayer() { }

	public bool AlreadyHaveThisWeapon() { }

	public bool AlreadyHaveThisWeaponWithMaxAmmo() { }

	public bool get_IsPlayerInsideAutoPickUpArea() { }

	public 丙丕丆丑丘七不三专 get_objectType() { }

	public virtual int GetCurrentAmmoInBackpack() { }

	public virtual int GetCurrentAmmoInClip() { }

	public ItemRarity GetRarity() { }

	public string GetWeaponName() { }

	public bool IsConsumable() { }

	public bool IsGadget() { }

	private void OnDestroy() { }

	protected virtual void Update() { }

	internal void 七万丒丈与丗丅不上(string 不丟丏丑丆丄丝丛丑, int 丘丙丝与专丆东丞丘, int 丑丐丂丕丁东丝丅东, 丙丕丆丑丘七不三专 且丆丘丞丗丙丂丙丙) { }

	internal void 七万丒丈与丗丅不上(string 不丟丏丑丆丄丝丛丑, int 丘丙丝与专丆东丞丘, 丙丕丆丑丘七不三专 且丆丘丞丗丙丂丙丙) { }

	private void 丅丂三上丂上丗丟不() { }

	private void 三丆丛丙丄专万丂丐() { }

	private void 上丂丗专丁丙丌万下() { }

	internal void 丏下丝丅丗丅丒丑丏(int 且万丂七丒丙丌且世) { }

	internal void 丑东丕丌丏与世且丏(int 丁丗世下七丒丑丏丒) { }

	internal 丛丐下下世上丑丅丌 丗丄万世业专丅丁丞() { }

	private Transform 且丛丝专三且丌专丄() { }

	protected void 丕丐下丁丘丏世丞丁() { }

	internal void 丞专丝不三三专与万(WeaponSounds 丗丐且丑丁与丄丗不) { }

	internal int 丞丘七丄丂丞丅上丕() { }

}
