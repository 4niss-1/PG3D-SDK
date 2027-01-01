namespace FluentValidation.Resources;

public abstract class Language
{
	private readonly Dictionary<string, string> _translations; //Field offset: 0x10

	protected Language() { }

	public virtual string GetTranslation(string key) { }

	public virtual void Translate(string key, string message) { }

	public void Translate(string message) { }

}
