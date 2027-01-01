namespace MoonSharp.Interpreter.Interop.RegistrationPolicies;

internal class PermanentRegistrationPolicy : IRegistrationPolicy
{

	public PermanentRegistrationPolicy() { }

	public bool AllowTypeAutoRegistration(Type type) { }

	public IUserDataDescriptor HandleRegistration(IUserDataDescriptor newDescriptor, IUserDataDescriptor oldDescriptor) { }

}
