#nullable enable

partial class OopForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!;
    private Label vehicleLabel = null!;
    private ComboBox vehicleBox = null!;
    private Label passengerLabel = null!;
    private NumericUpDown passengerInput = null!;
    private Button boardButton = null!;
    private Label distanceLabel = null!;
    private NumericUpDown distanceInput = null!;
    private Button resetButton = null!;
    private Label detailsLabel = null!;
    private Label fuelLabel = null!;
    private Label eventLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        vehicleLabel = new Label();
        vehicleBox = new ComboBox();
        passengerLabel = new Label();
        passengerInput = new NumericUpDown();
        boardButton = new Button();
        distanceLabel = new Label();
        distanceInput = new NumericUpDown();
        resetButton = new Button();
        detailsLabel = new Label();
        fuelLabel = new Label();
        eventLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)passengerInput).BeginInit();
        ((System.ComponentModel.ISupportInitialize)distanceInput).BeginInit();
        SuspendLayout();
        titleLabel.Name = "titleLabel";
        titleLabel.Location = new Point(24, 20);
        titleLabel.Size = new Size(466, 42);
        titleLabel.Text = "Тээврийн хэрэгсэл";
        titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        vehicleLabel.Name = "vehicleLabel";
        vehicleLabel.Location = new Point(26, 84);
        vehicleLabel.Size = new Size(170, 25);
        vehicleLabel.Text = "Төрөл";
        vehicleBox.Name = "vehicleBox";
        vehicleBox.Location = new Point(202, 81);
        vehicleBox.Size = new Size(270, 28);
        vehicleBox.DropDownStyle = ComboBoxStyle.DropDownList;
        vehicleBox.Items.AddRange(new object[] { "Суудлын машин", "Сургуулийн автобус" });
        vehicleBox.TabIndex = 0;
        vehicleBox.SelectedIndexChanged += VehicleChanged;
        passengerLabel.Name = "passengerLabel";
        passengerLabel.Location = new Point(26, 125);
        passengerLabel.Size = new Size(170, 25);
        passengerLabel.Text = "Нэмэх зорчигч";
        passengerInput.Name = "passengerInput";
        passengerInput.Location = new Point(202, 122);
        passengerInput.Size = new Size(92, 28);
        passengerInput.Minimum = 1;
        passengerInput.Maximum = 24;
        passengerInput.Value = 1;
        passengerInput.TabIndex = 1;
        boardButton.Name = "boardButton";
        boardButton.Location = new Point(305, 120);
        boardButton.Size = new Size(167, 32);
        boardButton.Text = "Зорчигч нэмэх";
        boardButton.TabIndex = 2;
        boardButton.Click += BoardClick;
        distanceLabel.Name = "distanceLabel";
        distanceLabel.Location = new Point(26, 166);
        distanceLabel.Size = new Size(170, 25);
        distanceLabel.Text = "Зай (км)";
        distanceInput.Name = "distanceInput";
        distanceInput.Location = new Point(202, 164);
        distanceInput.Size = new Size(92, 28);
        distanceInput.Maximum = 10000;
        distanceInput.Value = 100;
        distanceInput.TabIndex = 3;
        distanceInput.ValueChanged += DistanceChanged;
        resetButton.Name = "resetButton";
        resetButton.Location = new Point(305, 162);
        resetButton.Size = new Size(167, 32);
        resetButton.Text = "Эхнээс нь";
        resetButton.TabIndex = 4;
        resetButton.Click += ResetClick;
        detailsLabel.Name = "detailsLabel";
        detailsLabel.Location = new Point(26, 220);
        detailsLabel.Size = new Size(446, 31);
        detailsLabel.Text = "Зорчигч";
        detailsLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        fuelLabel.Name = "fuelLabel";
        fuelLabel.Location = new Point(26, 256);
        fuelLabel.Size = new Size(446, 29);
        fuelLabel.Text = "Шатахуун";
        eventLabel.Name = "eventLabel";
        eventLabel.Location = new Point(26, 293);
        eventLabel.Size = new Size(446, 29);
        eventLabel.Text = "Үйл явдал: зорчигч нэмэгдээгүй.";
        eventLabel.ForeColor = Color.FromArgb(30, 77, 135);

        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = boardButton;
        BackColor = Color.White;
        ClientSize = new Size(510, 348);
        Controls.AddRange(new Control[] { titleLabel, vehicleLabel, vehicleBox, passengerLabel, passengerInput, boardButton, distanceLabel, distanceInput, resetButton, detailsLabel, fuelLabel, eventLabel });
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "OopForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "02 · OOP жишээ";
        ((System.ComponentModel.ISupportInitialize)passengerInput).EndInit();
        ((System.ComponentModel.ISupportInitialize)distanceInput).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}