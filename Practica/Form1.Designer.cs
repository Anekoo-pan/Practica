namespace Practica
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
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            label1 = new Label();
            lstClientes = new ListBox();
            label2 = new Label();
            lstRefrescos = new ListBox();
            label3 = new Label();
            dgvInventario = new DataGridView();
            btnAgregarCola = new Button();
            btnPushPila = new Button();
            btnNuevo = new Button();
            btnAtenderCola = new Button();
            btnPopPila = new Button();
            btnEliminar = new Button();
            txtLog = new TextBox();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Red;
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(992, 75);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-24, -21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(169, 111);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30.48452F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36.1372833F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3781967F));
            tableLayoutPanel1.Controls.Add(lstClientes, 0, 1);
            tableLayoutPanel1.Controls.Add(label2, 1, 0);
            tableLayoutPanel1.Controls.Add(lstRefrescos, 1, 1);
            tableLayoutPanel1.Controls.Add(label3, 2, 0);
            tableLayoutPanel1.Controls.Add(dgvInventario, 2, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(btnAgregarCola, 0, 2);
            tableLayoutPanel1.Controls.Add(btnPushPila, 1, 2);
            tableLayoutPanel1.Controls.Add(btnNuevo, 2, 2);
            tableLayoutPanel1.Controls.Add(btnAtenderCola, 0, 3);
            tableLayoutPanel1.Controls.Add(btnPopPila, 1, 3);
            tableLayoutPanel1.Controls.Add(btnEliminar, 2, 3);
            tableLayoutPanel1.Controls.Add(txtLog, 0, 4);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 75);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 9.920634F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 49.6031761F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 11.9047613F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 11.9047613F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.Size = new Size(992, 511);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 3;
            label1.Text = "Fila Clientes";
            label1.Click += label1_Click;
            // 
            // lstClientes
            // 
            lstClientes.Dock = DockStyle.Fill;
            lstClientes.FormattingEnabled = true;
            lstClientes.Location = new Point(3, 53);
            lstClientes.Name = "lstClientes";
            lstClientes.Size = new Size(296, 247);
            lstClientes.TabIndex = 0;
            lstClientes.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(305, 0);
            label2.Name = "label2";
            label2.Size = new Size(149, 20);
            label2.TabIndex = 4;
            label2.Text = "Estante de productos";
            // 
            // lstRefrescos
            // 
            lstRefrescos.Dock = DockStyle.Fill;
            lstRefrescos.FormattingEnabled = true;
            lstRefrescos.Location = new Point(305, 53);
            lstRefrescos.Name = "lstRefrescos";
            lstRefrescos.Size = new Size(352, 247);
            lstRefrescos.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(663, 0);
            label3.Name = "label3";
            label3.Size = new Size(129, 20);
            label3.TabIndex = 5;
            label3.Text = "Inventario general";
            // 
            // dgvInventario
            // 
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventario.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dgvInventario.Dock = DockStyle.Fill;
            dgvInventario.Location = new Point(663, 53);
            dgvInventario.Name = "dgvInventario";
            dgvInventario.RowHeadersWidth = 51;
            dgvInventario.Size = new Size(326, 247);
            dgvInventario.TabIndex = 2;
            // 
            // btnAgregarCola
            // 
            btnAgregarCola.BackColor = Color.Yellow;
            btnAgregarCola.Dock = DockStyle.Fill;
            btnAgregarCola.FlatStyle = FlatStyle.Flat;
            btnAgregarCola.Location = new Point(3, 306);
            btnAgregarCola.Name = "btnAgregarCola";
            btnAgregarCola.Size = new Size(296, 54);
            btnAgregarCola.TabIndex = 6;
            btnAgregarCola.Text = "Llegada cliente";
            btnAgregarCola.UseVisualStyleBackColor = false;
            // 
            // btnPushPila
            // 
            btnPushPila.BackColor = Color.Yellow;
            btnPushPila.Dock = DockStyle.Fill;
            btnPushPila.FlatStyle = FlatStyle.Flat;
            btnPushPila.Location = new Point(305, 306);
            btnPushPila.Name = "btnPushPila";
            btnPushPila.Size = new Size(352, 54);
            btnPushPila.TabIndex = 7;
            btnPushPila.Text = "Surtir estante";
            btnPushPila.UseVisualStyleBackColor = false;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.Yellow;
            btnNuevo.Dock = DockStyle.Fill;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Location = new Point(663, 306);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(326, 54);
            btnNuevo.TabIndex = 8;
            btnNuevo.Text = "Nuevo producto";
            btnNuevo.UseVisualStyleBackColor = false;
            // 
            // btnAtenderCola
            // 
            btnAtenderCola.BackColor = Color.Yellow;
            btnAtenderCola.Dock = DockStyle.Fill;
            btnAtenderCola.FlatStyle = FlatStyle.Flat;
            btnAtenderCola.Location = new Point(3, 366);
            btnAtenderCola.Name = "btnAtenderCola";
            btnAtenderCola.Size = new Size(296, 54);
            btnAtenderCola.TabIndex = 9;
            btnAtenderCola.Text = "Atender cliente";
            btnAtenderCola.UseVisualStyleBackColor = false;
            // 
            // btnPopPila
            // 
            btnPopPila.BackColor = Color.Yellow;
            btnPopPila.Dock = DockStyle.Fill;
            btnPopPila.FlatStyle = FlatStyle.Flat;
            btnPopPila.Location = new Point(305, 366);
            btnPopPila.Name = "btnPopPila";
            btnPopPila.Size = new Size(352, 54);
            btnPopPila.TabIndex = 10;
            btnPopPila.Text = "Vender producto";
            btnPopPila.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Yellow;
            btnEliminar.Dock = DockStyle.Fill;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Location = new Point(663, 366);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(326, 54);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar inventario";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // txtLog
            // 
            tableLayoutPanel1.SetColumnSpan(txtLog, 3);
            txtLog.Dock = DockStyle.Fill;
            txtLog.Location = new Point(3, 426);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(986, 82);
            txtLog.TabIndex = 12;
            // 
            // Column1
            // 
            Column1.HeaderText = "ID";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Producto";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(992, 586);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private ListBox lstClientes;
        private ListBox lstRefrescos;
        private DataGridView dgvInventario;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnAgregarCola;
        private Button btnPushPila;
        private Button btnNuevo;
        private Button btnAtenderCola;
        private Button btnPopPila;
        private Button btnEliminar;
        private TextBox txtLog;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}
