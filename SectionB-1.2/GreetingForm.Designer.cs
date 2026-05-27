namespace SectionB_1._2
{
    partial class GreetingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblGreeting = new Label();
            SuspendLayout();
            // 
            // lblGreeting
            // 
            lblGreeting.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblGreeting.AutoSize = true;
            lblGreeting.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGreeting.Location = new Point(100, 150);
            lblGreeting.Name = "lblGreeting";
            lblGreeting.Size = new Size(200, 46);
            lblGreeting.TabIndex = 0;
            lblGreeting.Text = "Hello!";
            lblGreeting.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GreetingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 300);
            Controls.Add(lblGreeting);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "GreetingForm";
            Text = "Greeting";
            Load += GreetingForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGreeting;
    }
}
