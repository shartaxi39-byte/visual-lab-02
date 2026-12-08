internal enum VehicleKind { Car, Bus }

internal interface IEstimable
{
    decimal LitresFor(decimal distance);
}

internal abstract class Vehicle(int capacity) : IEstimable
{
    private int passengers;
    public int Capacity { get; } = capacity;
    public int Passengers => passengers;
    public abstract VehicleKind Kind { get; }
    protected abstract decimal FuelPer100Km { get; }
    public event EventHandler<int>? PassengerCountChanged;

    public void Board(int count)
    {
        if (count <= 0 || count > Capacity - passengers) throw new ArgumentOutOfRangeException(nameof(count));
        passengers += count;
        PassengerCountChanged?.Invoke(this, passengers);
    }

    public decimal LitresFor(decimal distance) => distance * FuelPer100Km / 100m;

    public virtual string Describe() => $"Зорчигч: {Passengers}/{Capacity}";
}

internal sealed class Car() : Vehicle(4)
{
    public override VehicleKind Kind => VehicleKind.Car;
    protected override decimal FuelPer100Km => 7;
    public override string Describe() => "Суудлын машин · " + base.Describe();
}

internal sealed class Bus() : Vehicle(24)
{
    public override VehicleKind Kind => VehicleKind.Bus;
    protected override decimal FuelPer100Km => 20;
    public override string Describe() => "Сургуулийн автобус · " + base.Describe();
}