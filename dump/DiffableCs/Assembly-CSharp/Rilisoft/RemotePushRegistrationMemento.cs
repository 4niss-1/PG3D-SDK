namespace Rilisoft;

[Obsolete("Use TokenMetadata instead")]
internal struct RemotePushRegistrationMemento : IEquatable<RemotePushRegistrationMemento>
{
	[SerializeField]
	private string registrationId; //Field offset: 0x0
	[SerializeField]
	private string registrationTime; //Field offset: 0x8
	[SerializeField]
	private string version; //Field offset: 0x10

	public string RegistrationId
	{
		 get { } //Length: 26
	}

	public string RegistrationTime
	{
		 get { } //Length: 27
	}

	public string Version
	{
		 get { } //Length: 27
	}

	public RemotePushRegistrationMemento(string 三三丁丟丛世丆专丐, DateTime 丘丆丁与业东丛三三, string 不丘丗丈丌丗万上与) { }

	public override bool Equals(RemotePushRegistrationMemento 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public string get_RegistrationId() { }

	public string get_RegistrationTime() { }

	public string get_Version() { }

	public virtual int GetHashCode() { }

}
