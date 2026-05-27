namespace SectionC
{
    partial class Form1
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
            lblOutput = new Label();
            lblCode = new Label();
            lblMake = new Label();
            lblQuantity = new Label();
            btnAdd = new Button();
            btnDelete = new Button();
            btnFind = new Button();
            txtCode = new TextBox();
            txtMake = new TextBox();
            txtQuantity = new TextBox();
            SuspendLayout();
            // 
            // lblOutput
            // 
            lblOutput.AccessibleDescription = "Output";
            lblOutput.Anchor = AnchorStyles.Top;
            lblOutput.AutoSize = true;
            lblOutput.BorderStyle = BorderStyle.FixedSingle;
            lblOutput.Enabled = false;
            lblOutput.Location = new Point(150, 29);
            lblOutput.MaximumSize = new Size(800, 60);
            lblOutput.MinimumSize = new Size(500, 30);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(500, 30);
            lblOutput.TabIndex = 0;
            lblOutput.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Location = new Point(176, 83);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(95, 20);
            lblCode.TabIndex = 1;
            lblCode.Text = "Mobile Code";
            // 
            // lblMake
            // 
            lblMake.AutoSize = true;
            lblMake.Location = new Point(176, 117);
            lblMake.Name = "lblMake";
            lblMake.Size = new Size(45, 20);
            lblMake.TabIndex = 2;
            lblMake.Text = "Make";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(176, 151);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(65, 20);
            lblQuantity.TabIndex = 3;
            lblQuantity.Text = "Quantity";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(176, 239);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(89, 36);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(561, 239);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(89, 36);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Find";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(385, 239);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(89, 36);
            btnFind.TabIndex = 9;
            btnFind.Text = "Delete";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += BtnFind_Click;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(348, 76);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(211, 27);
            txtCode.TabIndex = 10;
            // 
            // txtMake
            // 
            txtMake.Location = new Point(348, 110);
            txtMake.Name = "txtMake";
            txtMake.Size = new Size(211, 27);
            txtMake.TabIndex = 11;
            txtMake.TextChanged += textBox1_TextChanged;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(348, 143);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(211, 27);
            txtQuantity.TabIndex = 12;
            // 
            // Form1
            // 
            AccessibleDescription = "lblOutput";
            AccessibleRole = AccessibleRole.Alert;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 287);
            Controls.Add(txtQuantity);
            Controls.Add(txtMake);
            Controls.Add(txtCode);
            Controls.Add(btnFind);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lblQuantity);
            Controls.Add(lblMake);
            Controls.Add(lblCode);
            Controls.Add(lblOutput);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOutput;
        private Label lblCode;
        private Label lblMake;
        private Label lblQuantity;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnFind;
        private TextBox txtCode;
        private TextBox txtMake;
        private TextBox txtQuantity;
    }
}
