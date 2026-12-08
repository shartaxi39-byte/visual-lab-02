using System.Drawing.Imaging;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var form = new OopForm();
        if (args.Length == 2 && args[0] == "--verify")
        {
            form.Verify();
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-10000, -10000);
            form.ShowInTaskbar = false;
            form.Show();
            Application.DoEvents();
            using var image = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
            image.Save(args[1], ImageFormat.Png);
        }
        else Application.Run(form);
    }
}