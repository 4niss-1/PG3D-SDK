namespace FluentValidation.Internal;

public interface IConfigurable`2
{

	public TNext Configure(Action<TConfiguration> configurator) { }

}
