using VocabManager.Data;
using VocabManager.Forms;

ApplicationConfiguration.Initialize();
try
{
    Database.Initialize();
    VocabManager.Helpers.Theme.Load(VocabManager.Services.SettingsService.Get("Theme", "Dark"),
        VocabManager.Services.SettingsService.Get("FontSize", "100"));
    Application.Run(new MainForm());
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Application error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
