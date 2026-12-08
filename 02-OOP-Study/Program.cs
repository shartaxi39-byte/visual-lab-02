using System.Text;
Console.OutputEncoding = Encoding.UTF8;
var car = new Car("Toyota", 4);
var bus = new Bus("School Bus", 24);
var list = new[] { (Vehicle)car, bus };
int notifications = 0;
foreach (Vehicle v in list)
{
    v.PassengerCountChanged += (_, count) => { notifications++; Console.WriteLine($"  Үзэгдэл: {count} зорчигч"); };
    v.Board(2);
    Console.WriteLine(v.Describe());
    Console.WriteLine($"  100 км-д {((IEstimable)v).LitresFor(100):0.0} литр");
}
if (args.Contains("--test"))
{
    if (notifications != 2 || car.Passengers != 2 || bus.Passengers != 2 ||
        car.LitresFor(200) != 14 || bus.LitresFor(200) != 40 ||
        !car.Describe().Contains("Суудлын") || !bus.Describe().Contains("Автобус"))
        throw new InvalidOperationException("OOP checks failed.");
    try { car.Board(3); throw new InvalidOperationException("Capacity must be validated."); }
    catch (ArgumentException) { }
    Console.WriteLine("Бүх шалгалт амжилттай.");
}

enum VehicleKind { PassengerCar, SchoolBus }
interface IEstimable { decimal LitresFor(decimal kilometres); }

abstract class Vehicle : IEstimable
{
    private int passengers;
    protected Vehicle(string name, int capacity) { Name = name; Capacity = capacity; }
    public string Name { get; }
    public int Capacity { get; }
    public int Passengers => passengers;
    public abstract VehicleKind Kind { get; }
    public event EventHandler<int>? PassengerCountChanged;

    public void Board(int count)
    {
        if (count < 1 || count > Capacity - passengers)
            throw new ArgumentOutOfRangeException(nameof(count), "Сул суудлын тоонд таарах утга оруулна уу.");
        passengers += count;
        PassengerCountChanged?.Invoke(this, passengers);
    }

    public virtual string Describe() => $"{Name}: {Passengers}/{Capacity}";
    public abstract decimal LitresFor(decimal kilometres);
}

sealed class Car(string name, int capacity) : Vehicle(name, capacity)
{
    public override VehicleKind Kind => VehicleKind.PassengerCar;
    public override string Describe() => "Суудлын машин " + base.Describe();
    public override decimal LitresFor(decimal kilometres) => 7m * kilometres / 100m;
}

sealed class Bus(string name, int capacity) : Vehicle(name, capacity)
{
    public override VehicleKind Kind => VehicleKind.SchoolBus;
    public override string Describe() => "Автобус " + base.Describe();
    public override decimal LitresFor(decimal kilometres) => 20m * kilometres / 100m;
}