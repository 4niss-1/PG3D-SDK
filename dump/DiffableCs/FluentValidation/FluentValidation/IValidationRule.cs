namespace FluentValidation;

public interface IValidationRule
{

	public string[] RuleSets
	{
		 get { } //Length: 0
	}

	public void ApplyCondition(Func<PropertyValidatorContext, bool> predicate, ApplyConditionTo applyConditionTo = 0) { }

	public void ApplySharedCondition(Func<IValidationContext, bool> condition) { }

	public string[] get_RuleSets() { }

	public IEnumerable<ValidationFailure> Validate(IValidationContext context) { }

	public Task<IEnumerable<ValidationFailure>> ValidateAsync(IValidationContext context, CancellationToken cancellation) { }

}
