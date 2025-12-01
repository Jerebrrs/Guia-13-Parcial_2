namespace Guia_13_Parcial_2
{
    partial class FResumen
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
            lbResumen = new ListBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // lbResumen
            // 
            lbResumen.FormattingEnabled = true;
            lbResumen.ItemHeight = 15;
            lbResumen.Location = new Point(12, 12);
            lbResumen.Name = "lbResumen";
            lbResumen.Size = new Size(333, 199);
            lbResumen.TabIndex = 0;
            // 
            // button1
            // 
            button1.DialogResult = DialogResult.Cancel;
            button1.Location = new Point(118, 217);
            button1.Name = "button1";
            button1.Size = new Size(98, 32);
            button1.TabIndex = 1;
            button1.Text = "btnCerar";
            button1.UseVisualStyleBackColor = true;
            // 
            // FResumen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(367, 267);
            Controls.Add(button1);
            Controls.Add(lbResumen);
            Name = "FResumen";
            Text = "FResumen";
            ResumeLayout(false);
        }

        #endregion

        public ListBox lbResumen;
        private Button button1;
    }
}