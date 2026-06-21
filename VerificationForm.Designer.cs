namespace WindowsFoulPlayer_v1._0
{
    partial class VerificationForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            titleLabel = new Label();
            passwordTextBox = new TextBox();
            confirmButton = new Button();
            cancelButton = new Button();
            countdownLabel = new Label();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(83, 86);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(216, 20);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "WindowsFoulPlayer verification";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(83, 133);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.Size = new Size(125, 27);
            passwordTextBox.TabIndex = 1;
            // 
            // confirmButton
            // 
            confirmButton.Location = new Point(253, 133);
            confirmButton.Name = "confirmButton";
            confirmButton.Size = new Size(94, 29);
            confirmButton.TabIndex = 3;
            confirmButton.Text = "Confirmer";
            confirmButton.UseVisualStyleBackColor = true;
            confirmButton.Click += confirmButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(253, 191);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(94, 29);
            cancelButton.TabIndex = 4;
            cancelButton.Text = "Annuler";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // countdownLabel
            // 
            countdownLabel.AutoSize = true;
            countdownLabel.Location = new Point(83, 200);
            countdownLabel.Name = "countdownLabel";
            countdownLabel.Size = new Size(25, 20);
            countdownLabel.TabIndex = 5;
            countdownLabel.Text = "30";
            // 
            // VerificationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(countdownLabel);
            Controls.Add(cancelButton);
            Controls.Add(confirmButton);
            Controls.Add(passwordTextBox);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "VerificationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WindowsFoulPlayer Verification";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private TextBox passwordTextBox;
        private Button confirmButton;
        private Button cancelButton;
        private Label countdownLabel;
    }
}
