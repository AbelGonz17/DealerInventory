using DealerInventory.API.Domain.Entities;
using DealerInventory.API.Domain.Enums;
using DealerInventory.API.Infrastructure.Data;
using MediatR;
using System;

public class CreateVehicleHandler: IRequestHandler<CreateVehicleCommand, int>
{
	private readonly AppDbContext _db;
	public CreateVehicleHandler(AppDbContext db) => _db = db;

	public async Task<int> Handle(CreateVehicleCommand request, CancellationToken ct)
	{
		var vehicle = new Vehicle { Brand = request.Dto.Brand, 
			Color = request.Dto.Color, 
			Model = request.Dto.Model, 
			VIN = request.Dto.VIN,
			Price = request.Dto.Price,
			Status = VehicleStatus.Available};
		_db.Vehicles.Add(vehicle);
		await _db.SaveChangesAsync(ct);
		return vehicle.Id;
    }
}
