using MediatR;

public record CreateVehicleCommand(CreateVehicleDto Dto) : IRequest<int>;	

