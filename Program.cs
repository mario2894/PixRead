namespace PixRead;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var mutex = new Mutex(true, "PixRead.SingleInstance.7c1f2b", out bool isFirstInstance);
        if (!isFirstInstance)
        {
            MessageBox.Show("PixRead is already running. Look for its icon in the system tray.",
                "PixRead", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new TrayContext());
    }
}
