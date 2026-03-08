using FluentValidation;
using System;

public class CreateVehicleValidator : AbstractValidator<CreateVehicleCommand>
{
	public CreateVehicleValidator()
	{
		RuleFor(x => x.Dto.Brand)
			.NotEmpty().MaximumLength(100);
		RuleFor(x => x.Dto.Year).InclusiveBetween(1900, DateTime.Now.Year + 1);
		RuleFor(x => x.Dto.Price).GreaterThan(0);
    }	
}
