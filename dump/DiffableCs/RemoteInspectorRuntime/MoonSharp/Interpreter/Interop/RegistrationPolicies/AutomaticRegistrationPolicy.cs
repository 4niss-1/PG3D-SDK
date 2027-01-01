namespace MoonSharp.Interpreter.Interop.RegistrationPolicies;

internal class AutomaticRegistrationPolicy : DefaultRegistrationPolicy
{

	public AutomaticRegistrationPolicy() { }

	public override bool AllowTypeAutoRegistration(Type type) { }

}
