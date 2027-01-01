namespace MoonSharp.Interpreter.Interop.RegistrationPolicies;

internal class DefaultRegistrationPolicy : IRegistrationPolicy
{

	public DefaultRegistrationPolicy() { }

	public virtual bool AllowTypeAutoRegistration(Type type) { }

	public IUserDataDescriptor HandleRegistration(IUserDataDescriptor newDescriptor, IUserDataDescriptor oldDescriptor) { }

}
