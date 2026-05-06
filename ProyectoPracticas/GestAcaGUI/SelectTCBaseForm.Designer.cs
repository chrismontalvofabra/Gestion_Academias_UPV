using System.Drawing;
using System.Windows.Forms;

namespace GestAcaGUI
{
    partial class SelectTCBaseForm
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
            this.components = new System.ComponentModel.Container();
            this.courseComboBox = new System.Windows.Forms.ComboBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.btnInitialize = new System.Windows.Forms.Button();
            this.btnPrintBD = new System.Windows.Forms.Button();
            this.btnEraseBD = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Inicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Días = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Duración = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cuotas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Descripción = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.taughtCourseBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtTest = new System.Windows.Forms.Label();
            this.lblComment = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.taughtCourseBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // courseComboBox
            // 
            this.courseComboBox.FormattingEnabled = true;
            this.courseComboBox.Location = new System.Drawing.Point(152, 57);
            this.courseComboBox.Name = "courseComboBox";
            this.courseComboBox.Size = new System.Drawing.Size(283, 24);
            this.courseComboBox.TabIndex = 0;
            this.courseComboBox.SelectedIndexChanged += new System.EventHandler(this.courseComboBox_SelectedIndexChanged);
            // 
            // lblCourse
            // 
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCourse.Location = new System.Drawing.Point(69, 57);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(68, 20);
            this.lblCourse.TabIndex = 1;
            this.lblCourse.Text = "Cursos:";
            // 
            // btnInitialize
            // 
            this.btnInitialize.Location = new System.Drawing.Point(762, 12);
            this.btnInitialize.Name = "btnInitialize";
            this.btnInitialize.Size = new System.Drawing.Size(111, 36);
            this.btnInitialize.TabIndex = 3;
            this.btnInitialize.Text = "InitializeBD";
            this.btnInitialize.UseVisualStyleBackColor = true;
            this.btnInitialize.Click += new System.EventHandler(this.btnInitialize_Click);
            // 
            // btnPrintBD
            // 
            this.btnPrintBD.Location = new System.Drawing.Point(879, 12);
            this.btnPrintBD.Name = "btnPrintBD";
            this.btnPrintBD.Size = new System.Drawing.Size(103, 36);
            this.btnPrintBD.TabIndex = 4;
            this.btnPrintBD.Text = "PrintBD";
            this.btnPrintBD.UseVisualStyleBackColor = true;
            this.btnPrintBD.Click += new System.EventHandler(this.btnPrintBD_Click);
            // 
            // btnEraseBD
            // 
            this.btnEraseBD.Location = new System.Drawing.Point(762, 52);
            this.btnEraseBD.Name = "btnEraseBD";
            this.btnEraseBD.Size = new System.Drawing.Size(111, 32);
            this.btnEraseBD.TabIndex = 5;
            this.btnEraseBD.Text = "Erase";
            this.btnEraseBD.UseVisualStyleBackColor = true;
            this.btnEraseBD.Click += new System.EventHandler(this.btnEraseBD_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnExit.FlatAppearance.BorderSize = 2;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Black;
            this.btnExit.Location = new System.Drawing.Point(909, 479);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(108, 38);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Salir";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.Location = new System.Drawing.Point(771, 479);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(108, 38);
            this.btnSelect.TabIndex = 8;
            this.btnSelect.Text = "Seleccionar";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Inicio,
            this.Fin,
            this.Días,
            this.Duración,
            this.Cuotas,
            this.Precio,
            this.Descripción});
            this.dataGridView1.DataSource = this.taughtCourseBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(30, 110);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1026, 341);
            this.dataGridView1.TabIndex = 9;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ds_Id";
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ID.Width = 47;
            // 
            // Inicio
            // 
            this.Inicio.DataPropertyName = "ds_StartDate";
            this.Inicio.HeaderText = "Inicio";
            this.Inicio.MinimumWidth = 6;
            this.Inicio.Name = "Inicio";
            this.Inicio.ReadOnly = true;
            this.Inicio.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Inicio.Width = 110;
            // 
            // Fin
            // 
            this.Fin.DataPropertyName = "ds_EndDate";
            this.Fin.HeaderText = "Fin";
            this.Fin.MinimumWidth = 6;
            this.Fin.Name = "Fin";
            this.Fin.ReadOnly = true;
            this.Fin.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Fin.Width = 75;
            // 
            // Días
            // 
            this.Días.DataPropertyName = "ds_TeachingDay";
            this.Días.HeaderText = "Día";
            this.Días.MinimumWidth = 6;
            this.Días.Name = "Días";
            this.Días.ReadOnly = true;
            this.Días.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Días.Width = 80;
            // 
            // Duración
            // 
            this.Duración.DataPropertyName = "ds_SessionDuration";
            this.Duración.HeaderText = "Duración";
            this.Duración.MinimumWidth = 6;
            this.Duración.Name = "Duración";
            this.Duración.ReadOnly = true;
            this.Duración.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Duración.Width = 63;
            // 
            // Cuotas
            // 
            this.Cuotas.DataPropertyName = "ds_Quotas";
            this.Cuotas.HeaderText = "Cuotas";
            this.Cuotas.MinimumWidth = 6;
            this.Cuotas.Name = "Cuotas";
            this.Cuotas.ReadOnly = true;
            this.Cuotas.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Cuotas.Width = 63;
            // 
            // Precio
            // 
            this.Precio.DataPropertyName = "ds_TotalPrice";
            this.Precio.HeaderText = "Precio";
            this.Precio.MinimumWidth = 6;
            this.Precio.Name = "Precio";
            this.Precio.ReadOnly = true;
            this.Precio.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Precio.Width = 63;
            // 
            // Descripción
            // 
            this.Descripción.DataPropertyName = "ds_Description";
            this.Descripción.HeaderText = "Descripción";
            this.Descripción.MinimumWidth = 6;
            this.Descripción.Name = "Descripción";
            this.Descripción.ReadOnly = true;
            this.Descripción.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Descripción.Width = 216;
            // 
            // txtTest
            // 
            this.txtTest.AutoSize = true;
            this.txtTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTest.Location = new System.Drawing.Point(614, 39);
            this.txtTest.Name = "txtTest";
            this.txtTest.Size = new System.Drawing.Size(121, 18);
            this.txtTest.TabIndex = 10;
            this.txtTest.Text = "TestingButtons";
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComment.Location = new System.Drawing.Point(172, 486);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(550, 20);
            this.lblComment.TabIndex = 11;
            this.lblComment.Text = "INSERTAR COMENTARIO: AULA/PROFESOR ASIGNADO O NO";
            // 
            // SelectTCBaseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1088, 547);
            this.Controls.Add(this.lblComment);
            this.Controls.Add(this.txtTest);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnEraseBD);
            this.Controls.Add(this.btnPrintBD);
            this.Controls.Add(this.btnInitialize);
            this.Controls.Add(this.lblCourse);
            this.Controls.Add(this.courseComboBox);
            this.Name = "SelectTCBaseForm";
            this.Text = "Selección de Curso";
            this.Load += new System.EventHandler(this.SelectTCBaseForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.taughtCourseBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.ComboBox courseComboBox;
        protected System.Windows.Forms.Label lblCourse;
        protected System.Windows.Forms.Button btnInitialize;
        protected System.Windows.Forms.Button btnPrintBD;
        protected System.Windows.Forms.Button btnEraseBD;
        protected System.Windows.Forms.Button btnExit;
        protected System.Windows.Forms.Button btnSelect;
        protected BindingSource taughtCourseBindingSource;
        protected Label txtTest;
        protected Label lblComment;
        public DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Inicio;
        private DataGridViewTextBoxColumn Fin;
        private DataGridViewTextBoxColumn Días;
        private DataGridViewTextBoxColumn Duración;
        private DataGridViewTextBoxColumn Cuotas;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn Descripción;
    }
}