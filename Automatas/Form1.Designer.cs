namespace Automatas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnSeleccionar = new Button();
            lblArchivo = new Label();
            txtEditor = new SyncTextBox();
            btnGuardar = new Button();
            btnGuardarComo = new Button();
            txtLineas = new SyncTextBox();
            btnCompilar = new Button();
            txtErrors = new SyncTextBox();
            SuspendLayout();
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSeleccionar.Image = (Image)resources.GetObject("btnSeleccionar.Image");
            btnSeleccionar.ImageAlign = ContentAlignment.MiddleLeft;
            btnSeleccionar.Location = new Point(20, 12);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Padding = new Padding(8, 0, 0, 0);
            btnSeleccionar.Size = new Size(200, 48);
            btnSeleccionar.TabIndex = 0;
            btnSeleccionar.Text = "Abrir Archivo .txt";
            btnSeleccionar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // lblArchivo
            // 
            lblArchivo.AutoSize = true;
            lblArchivo.Location = new Point(20, 66);
            lblArchivo.Name = "lblArchivo";
            lblArchivo.RightToLeft = RightToLeft.Yes;
            lblArchivo.Size = new Size(200, 20);
            lblArchivo.TabIndex = 1;
            lblArchivo.Text = "Ningun archivo seleccionado";
            lblArchivo.TextAlign = ContentAlignment.TopRight;
            // 
            // txtEditor
            // 
            txtEditor.AcceptsTab = true;
            txtEditor.BackColor = SystemColors.InactiveBorder;
            txtEditor.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEditor.Location = new Point(60, 120);
            txtEditor.Multiline = true;
            txtEditor.Name = "txtEditor";
            txtEditor.ScrollBars = ScrollBars.Both;
            txtEditor.Size = new Size(900, 496);
            txtEditor.TabIndex = 2;
            txtEditor.Text = "JuniorCorre ¿\r\n    \r\n?\r\n";
            txtEditor.WordWrap = false;
            txtEditor.TextChanged += txtEditor_TextChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.Enabled = false;
            btnGuardar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(760, 12);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Padding = new Padding(8, 0, 0, 0);
            btnGuardar.Size = new Size(200, 48);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnGuardarComo
            // 
            btnGuardarComo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnGuardarComo.Image = (Image)resources.GetObject("btnGuardarComo.Image");
            btnGuardarComo.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarComo.Location = new Point(760, 66);
            btnGuardarComo.Name = "btnGuardarComo";
            btnGuardarComo.Padding = new Padding(8, 0, 0, 0);
            btnGuardarComo.Size = new Size(200, 48);
            btnGuardarComo.TabIndex = 4;
            btnGuardarComo.Text = "Guardar como...";
            btnGuardarComo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGuardarComo.UseVisualStyleBackColor = true;
            btnGuardarComo.Click += btnGuardarComo_Click;
            // 
            // txtLineas
            // 
            txtLineas.BackColor = SystemColors.ControlLight;
            txtLineas.BorderStyle = BorderStyle.None;
            txtLineas.Enabled = false;
            txtLineas.Font = new Font("Consolas", 10F);
            txtLineas.Location = new Point(20, 120);
            txtLineas.Multiline = true;
            txtLineas.Name = "txtLineas";
            txtLineas.ReadOnly = true;
            txtLineas.Size = new Size(40, 496);
            txtLineas.TabIndex = 5;
            txtLineas.TextAlign = HorizontalAlignment.Right;
            // 
            // btnCompilar
            // 
            btnCompilar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompilar.Location = new Point(460, 12);
            btnCompilar.Name = "btnCompilar";
            btnCompilar.Padding = new Padding(8, 0, 0, 0);
            btnCompilar.Size = new Size(200, 48);
            btnCompilar.TabIndex = 6;
            btnCompilar.Text = "Compilar";
            btnCompilar.UseVisualStyleBackColor = true;
            btnCompilar.Click += btnCompilar_Click;
            // 
            // txtErrors
            // 
            txtErrors.AcceptsTab = true;
            txtErrors.BackColor = SystemColors.InactiveBorder;
            txtErrors.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtErrors.Location = new Point(20, 622);
            txtErrors.Multiline = true;
            txtErrors.Name = "txtErrors";
            txtErrors.ReadOnly = true;
            txtErrors.ScrollBars = ScrollBars.Both;
            txtErrors.Size = new Size(940, 153);
            txtErrors.TabIndex = 7;
            txtErrors.WordWrap = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(982, 787);
            Controls.Add(txtErrors);
            Controls.Add(btnCompilar);
            Controls.Add(txtLineas);
            Controls.Add(btnGuardarComo);
            Controls.Add(btnGuardar);
            Controls.Add(txtEditor);
            Controls.Add(lblArchivo);
            Controls.Add(btnSeleccionar);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Analizador Léxico";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSeleccionar;
        private Label lblArchivo;
        private SyncTextBox txtEditor;
        private Button btnGuardar;
        private Button btnGuardarComo;
        private SyncTextBox txtLineas;
        private Button btnCompilar;
        private SyncTextBox txtErrors;
    }
}
