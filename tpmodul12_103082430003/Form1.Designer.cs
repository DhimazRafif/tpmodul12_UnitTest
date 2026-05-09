namespace tpmodul12_103082430003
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
            tbAngka = new TextBox();
            btnInput = new Button();
            lblHasil = new Label();
            SuspendLayout();
            // 
            // tbAngka
            // 
            tbAngka.Location = new Point(319, 113);
            tbAngka.Name = "tbAngka";
            tbAngka.Size = new Size(125, 27);
            tbAngka.TabIndex = 0;
            // 
            // btnInput
            // 
            btnInput.Location = new Point(486, 111);
            btnInput.Name = "btnInput";
            btnInput.Size = new Size(94, 29);
            btnInput.TabIndex = 1;
            btnInput.Text = "Input";
            btnInput.UseVisualStyleBackColor = true;
            btnInput.Click += btnInput_Click;
            // 
            // lblHasil
            // 
            lblHasil.AutoSize = true;
            lblHasil.Location = new Point(343, 165);
            lblHasil.Name = "lblHasil";
            lblHasil.Size = new Size(42, 20);
            lblHasil.TabIndex = 2;
            lblHasil.Text = "Hasil";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblHasil);
            Controls.Add(btnInput);
            Controls.Add(tbAngka);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbAngka;
        private Button btnInput;
        private Label lblHasil;
    }
}
