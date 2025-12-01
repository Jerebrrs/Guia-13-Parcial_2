namespace Guia_13_Parcial_2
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
            btnRegistrar = new Button();
            btnCargarViaje = new Button();
            btnResumen = new Button();
            btnSalir = new Button();
            listBoxPatentes = new ListBox();
            label1 = new Label();
            lbViajes = new Label();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(24, 29);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(90, 51);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnCargarViaje
            // 
            btnCargarViaje.Location = new Point(24, 86);
            btnCargarViaje.Name = "btnCargarViaje";
            btnCargarViaje.Size = new Size(90, 51);
            btnCargarViaje.TabIndex = 1;
            btnCargarViaje.Text = "Cargar Viaje";
            btnCargarViaje.UseVisualStyleBackColor = true;
            btnCargarViaje.Click += btnCargarViaje_Click_1;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(24, 143);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(90, 51);
            btnResumen.TabIndex = 2;
            btnResumen.Text = "Resunen Final";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnSalir
            // 
            btnSalir.DialogResult = DialogResult.Cancel;
            btnSalir.Location = new Point(24, 200);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(90, 51);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // listBoxPatentes
            // 
            listBoxPatentes.FormattingEnabled = true;
            listBoxPatentes.ItemHeight = 15;
            listBoxPatentes.Location = new Point(149, 34);
            listBoxPatentes.Name = "listBoxPatentes";
            listBoxPatentes.Size = new Size(335, 169);
            listBoxPatentes.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(149, 218);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 5;
            label1.Text = "Viajes:";
            // 
            // lbViajes
            // 
            lbViajes.AutoSize = true;
            lbViajes.Location = new Point(204, 218);
            lbViajes.Name = "lbViajes";
            lbViajes.Size = new Size(0, 15);
            lbViajes.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(499, 298);
            Controls.Add(lbViajes);
            Controls.Add(label1);
            Controls.Add(listBoxPatentes);
            Controls.Add(btnSalir);
            Controls.Add(btnResumen);
            Controls.Add(btnCargarViaje);
            Controls.Add(btnRegistrar);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Button btnCargarViaje;
        private Button btnResumen;
        private Button btnSalir;
        private ListBox listBoxPatentes;
        private Label label1;
        private Label lbViajes;
    }
}
