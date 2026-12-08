internal partial class OopForm : Form
{
    private Vehicle current = new Car();

    public OopForm()
    {
        InitializeComponent();
        current.PassengerCountChanged += OnPassengersChanged;
        vehicleBox.SelectedIndex = 0;
        RefreshDetails();
    }

    private void VehicleChanged(object? sender, EventArgs e)
    {
        if (vehicleBox.SelectedIndex < 0) return;
        current.PassengerCountChanged -= OnPassengersChanged;
        current = vehicleBox.SelectedIndex == 0 ? new Car() : new Bus();
        current.PassengerCountChanged += OnPassengersChanged;
        eventLabel.Text = "Үйл явдал: зорчигч нэмэгдээгүй.";
        RefreshDetails();
    }

    private void BoardClick(object? sender, EventArgs e)
    {
        try { current.Board((int)passengerInput.Value); }
        catch (ArgumentOutOfRangeException) { eventLabel.Text = "Суудлын тоо хүрэлцэхгүй байна."; }
    }

    private void OnPassengersChanged(object? sender, int count)
    {
        eventLabel.Text = $"Үйл явдал: нийт {count} зорчигчтой боллоо.";
        RefreshDetails();
    }

    private void RefreshDetails()
    {
        detailsLabel.Text = current.Describe();
        IEstimable estimable = current;
        fuelLabel.Text = $"Шатахуун: {estimable.LitresFor(distanceInput.Value):0.##} л";
    }

    private void DistanceChanged(object? sender, EventArgs e) => RefreshDetails();
    private void ResetClick(object? sender, EventArgs e) => VehicleChanged(sender, e);

    internal void Verify()
    {
        passengerInput.Value = 2;
        BoardClick(this, EventArgs.Empty);
        Check(current is Car && current.Passengers == 2 && eventLabel.Text.Contains("нийт 2"));
        passengerInput.Value = 3;
        BoardClick(this, EventArgs.Empty);
        Check(current.Passengers == 2 && eventLabel.Text.Contains("хүрэлцэхгүй"));
        vehicleBox.SelectedIndex = 1;
        distanceInput.Value = 200;
        Check(current is Bus && current.Passengers == 0 && fuelLabel.Text == "Шатахуун: 40 л");
        passengerInput.Value = 4;
        BoardClick(this, EventArgs.Empty);
        Check(current.Passengers == 4 && detailsLabel.Text.Contains("4/24"));
        ResetClick(this, EventArgs.Empty);
        Check(current.Passengers == 0);
        BoardClick(this, EventArgs.Empty);
    }

    private static void Check(bool condition)
    {
        if (!condition) throw new InvalidOperationException("OOP interface check failed.");
    }
}