namespace TP3
{
    partial class Resultados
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
            this.DG1 = new System.Windows.Forms.DataGridView();
            this.sistemaCongresosDataSet1 = new TP3.SistemaCongresosDataSet();
            this.sistemaCongresosDataSet2 = new TP3.SistemaCongresosDataSet();
            this.label2 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MnuRes = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuArt = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuConArt = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuRegArt = new System.Windows.Forms.ToolStripMenuItem();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.DG1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemaCongresosDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemaCongresosDataSet2)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DG1
            // 
            this.DG1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG1.Location = new System.Drawing.Point(27, 48);
            this.DG1.Name = "DG1";
            this.DG1.Size = new System.Drawing.Size(725, 315);
            this.DG1.TabIndex = 1;
            // 
            // sistemaCongresosDataSet1
            // 
            this.sistemaCongresosDataSet1.DataSetName = "SistemaCongresosDataSet";
            this.sistemaCongresosDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sistemaCongresosDataSet2
            // 
            this.sistemaCongresosDataSet2.DataSetName = "SistemaCongresosDataSet";
            this.sistemaCongresosDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Resultados";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MnuRes,
            this.MnuArt});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MnuRes
            // 
            this.MnuRes.Name = "MnuRes";
            this.MnuRes.Size = new System.Drawing.Size(76, 20);
            this.MnuRes.Text = "Resultados";
            // 
            // MnuArt
            // 
            this.MnuArt.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MnuConArt,
            this.MnuRegArt});
            this.MnuArt.Name = "MnuArt";
            this.MnuArt.Size = new System.Drawing.Size(66, 20);
            this.MnuArt.Text = "Artículos";
            // 
            // MnuConArt
            // 
            this.MnuConArt.Name = "MnuConArt";
            this.MnuConArt.Size = new System.Drawing.Size(121, 22);
            this.MnuConArt.Text = "Consulta";
            // 
            // MnuRegArt
            // 
            this.MnuRegArt.Name = "MnuRegArt";
            this.MnuRegArt.Size = new System.Drawing.Size(121, 22);
            this.MnuRegArt.Text = "Registro";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(33, 391);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(169, 20);
            this.textBox1.TabIndex = 7;
            this.textBox1.Visible = false;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(227, 391);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(168, 20);
            this.textBox2.TabIndex = 8;
            this.textBox2.Visible = false;
            // 
            // Resultados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DG1);
            this.Name = "Resultados";
            this.Text = "Ejecutar consultas";
            this.Load += new System.EventHandler(this.Resultados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DG1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemaCongresosDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemaCongresosDataSet2)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView DG1;
        private SistemaCongresosDataSet sistemaCongresosDataSet1;
        private SistemaCongresosDataSet sistemaCongresosDataSet2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MnuRes;
        private System.Windows.Forms.ToolStripMenuItem MnuArt;
        private System.Windows.Forms.ToolStripMenuItem MnuConArt;
        private System.Windows.Forms.ToolStripMenuItem MnuRegArt;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
    }
}