namespace BibliotecaRemake
{
    partial class TelaPrincipal
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tbControl = new MaterialSkin.Controls.MaterialTabControl();
            this.tbpPrincipal = new System.Windows.Forms.TabPage();
            this.btnErro = new System.Windows.Forms.Button();
            this.tbpErro = new System.Windows.Forms.TabPage();
            this.tbControl.SuspendLayout();
            this.tbpPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbControl
            // 
            this.tbControl.Controls.Add(this.tbpPrincipal);
            this.tbControl.Controls.Add(this.tbpErro);
            this.tbControl.Depth = 0;
            this.tbControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbControl.Location = new System.Drawing.Point(0, 0);
            this.tbControl.MouseState = MaterialSkin.MouseState.HOVER;
            this.tbControl.Name = "tbControl";
            this.tbControl.SelectedIndex = 0;
            this.tbControl.Size = new System.Drawing.Size(800, 450);
            this.tbControl.TabIndex = 2;
            // 
            // tbpPrincipal
            // 
            this.tbpPrincipal.Controls.Add(this.btnErro);
            this.tbpPrincipal.Location = new System.Drawing.Point(4, 22);
            this.tbpPrincipal.Name = "tbpPrincipal";
            this.tbpPrincipal.Padding = new System.Windows.Forms.Padding(3);
            this.tbpPrincipal.Size = new System.Drawing.Size(792, 424);
            this.tbpPrincipal.TabIndex = 0;
            this.tbpPrincipal.Text = "Tela Principal";
            this.tbpPrincipal.UseVisualStyleBackColor = true;
            // 
            // btnErro
            // 
            this.btnErro.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnErro.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnErro.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnErro.ForeColor = System.Drawing.Color.Transparent;
            this.btnErro.Location = new System.Drawing.Point(252, 165);
            this.btnErro.Name = "btnErro";
            this.btnErro.Size = new System.Drawing.Size(228, 68);
            this.btnErro.TabIndex = 0;
            this.btnErro.Text = "Erro";
            this.btnErro.UseVisualStyleBackColor = false;
            this.btnErro.Click += new System.EventHandler(this.btnErro_Click);
            // 
            // tbpErro
            // 
            this.tbpErro.Location = new System.Drawing.Point(4, 22);
            this.tbpErro.Name = "tbpErro";
            this.tbpErro.Padding = new System.Windows.Forms.Padding(3);
            this.tbpErro.Size = new System.Drawing.Size(792, 424);
            this.tbpErro.TabIndex = 1;
            this.tbpErro.Text = "Tela Erro";
            this.tbpErro.UseVisualStyleBackColor = true;
            // 
            // TelaPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tbControl);
            this.Name = "TelaPrincipal";
            this.Text = "Tela Principal";
            this.tbControl.ResumeLayout(false);
            this.tbpPrincipal.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialTabControl tbControl;
        private System.Windows.Forms.TabPage tbpPrincipal;
        private System.Windows.Forms.TabPage tbpErro;
        private System.Windows.Forms.Button btnErro;
    }
}

