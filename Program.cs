using WindowsFoulPlayer.Models;
using WindowsFoulPlayer.Services;


namespace WindowsFoulPlayer_v1._0
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            ConfigService configService = new ConfigService();

            if (configService.ConfigExists())
            {
                AppConfig config;

                try
                {
                    config = configService.LoadConfig();
                }
                catch
                {
                    MessageBox.Show(
                        "Le fichier de configuration est illisible ou corrompu.\n\nIl a été mis de côté automatiquement. Vous allez pouvoir recréer une configuration propre.",
                        "Configuration corrompue",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Application.Run(new SetupForm());
                    return;
                }

                if (config.AutomaticSessionCleanupEnabled)
                {
                    SessionCleanupService sessionCleanupService = new SessionCleanupService();
                    sessionCleanupService.CleanupOldSessions(config.SessionRetentionDays);
                }

                if (config.TelegramEnabled)
                {
                    OutgoingTelegramService outgoingTelegramService = new OutgoingTelegramService();
                    await outgoingTelegramService.ProcessPendingAlertsAsync(
                        config.TelegramBotToken,
                        config.TelegramChatId
                    );
                }

                Application.Run(new VerificationForm());
            }
            else
            {
                Application.Run(new SetupForm());
            }
        }
    }
}