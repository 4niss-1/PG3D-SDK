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

	public RemotePushRegistrationMemento(string 丌丅丕丒与业上三丄, DateTime 丗丁丗一七七丛专一, string 东丛丟丐丆丁丗不丗) { }

	public bool Equals(RemotePushRegistrationMemento 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	public string get_RegistrationId() { }

	public string get_RegistrationTime() { }

	public string get_Version() { }

	public override int GetHashCode() { }

}
