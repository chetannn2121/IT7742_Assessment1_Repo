using System.Globalization;

namespace bankGUI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture =
            CultureInfo.GetCultureInfo("en-NZ");

        CultureInfo.DefaultThreadCurrentUICulture =
            CultureInfo.GetCultureInfo("en-NZ");

        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}