namespace Rilisoft;

public struct SkinsMemento : IEquatable<SkinsMemento>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SkinMemento, String> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string 丒丛一丟丐业一丂业(SkinMemento s) { }

	}

	private readonly bool _conflicted; //Field offset: 0x0
	[SerializeField]
	private CapeMemento cape; //Field offset: 0x8
	[SerializeField]
	private List<SkinMemento> skins; //Field offset: 0x20
	[SerializeField]
	private List<String> deletedSkins; //Field offset: 0x28

	public CapeMemento Cape
	{
		 get { } //Length: 21
	}

	public bool Conflicted
	{
		 get { } //Length: 4
	}

	public List<String> DeletedSkins
	{
		 get { } //Length: 122
	}

	public List<SkinMemento> Skins
	{
		 get { } //Length: 122
	}

	public SkinsMemento(IEnumerable<SkinMemento> 丂与专一七丞丗丏丄, IEnumerable<String> 七东且一丛专丏丂一, CapeMemento 丑丈东丌与世七丅丞) { }

	public SkinsMemento(IEnumerable<SkinMemento> 丂与专一七丞丗丏丄, IEnumerable<String> 七东且一丛专丏丂一, CapeMemento 丑丈东丌与世七丅丞, bool 丘丑丞与丈丗丆丛东) { }

	public override bool Equals(SkinsMemento 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public CapeMemento get_Cape() { }

	public bool get_Conflicted() { }

	public List<String> get_DeletedSkins() { }

	public List<SkinMemento> get_Skins() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	public Dictionary<String, SkinMemento> 三与且丕上丗丏与不() { }

	internal static SkinsMemento 业业丙不丝一丕与丈(SkinsMemento 丙丘丄三丙丗丁丟丑, SkinsMemento 丒丟丂与下丅丒丅丝) { }

}
