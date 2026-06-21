using System;
using System.Windows.Forms;
using WindowsFoulPlayer.Services;

namespace WindowsFoulPlayer
{
    public partial class StopShortcutCaptureForm : Form
    {
        public string NormalizedShortcut { get; private set; } = "";

        public StopShortcutCaptureForm()
        {
            InitializeComponent();

            this.Text = "Définir le raccourci d'arrêt";
            this.Width = 450;
            this.Height = 180;
            this.StartPosition = FormStartPosition.CenterParent;
            this.KeyPreview = true;

            Label instructionLabel = new Label
            {
                Text = "Appuyez sur la combinaison de touches à utiliser comme raccourci secret d'arrêt.",
                AutoSize = false,
                Width = 400,
                Height = 50,
                Left = 20,
                Top = 20
            };

            Label exampleLabel = new Label
            {
                Text = "Exemple : Ctrl + Alt + Entrée",
                AutoSize = false,
                Width = 400,
                Height = 30,
                Left = 20,
                Top = 70
            };

            Button cancelButton = new Button
            {
                Text = "Annuler",
                Width = 100,
                Height = 30,
                Left = 320,
                Top = 100
            };

            cancelButton.Click += (sender, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.Add(instructionLabel);
            this.Controls.Add(exampleLabel);
            this.Controls.Add(cancelButton);

            this.KeyDown += StopShortcutCaptureForm_KeyDown;
        }

        private void StopShortcutCaptureForm_KeyDown(object? sender, KeyEventArgs e)
        {
            ShortcutService shortcutService = new ShortcutService();

            string normalizedShortcut = shortcutService.NormalizeShortcut(e);

            if (string.IsNullOrWhiteSpace(normalizedShortcut))
            {
                return;
            }

            NormalizedShortcut = normalizedShortcut;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}