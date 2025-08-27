namespace pryDeganiFacundoSp1
{
    partial class Frm2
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
            lbl1 = new Label();
            btnAceptar = new Button();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.BorderStyle = BorderStyle.Fixed3D;
            lbl1.Cursor = Cursors.IBeam;
            lbl1.Font = new Font("Segoe UI", 24F);
            lbl1.Location = new Point(84, 92);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(384, 47);
            lbl1.TabIndex = 0;
            lbl1.Text = "BIENVENIDO AL SISTEMA";
            lbl1.Click += lbl1_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Font = new Font("Segoe UI", 24F);
            btnAceptar.Location = new Point(183, 142);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(161, 52);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // Frm2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 244);
            Controls.Add(btnAceptar);
            Controls.Add(lbl1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Frm2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Button btnAceptar;
    }
}