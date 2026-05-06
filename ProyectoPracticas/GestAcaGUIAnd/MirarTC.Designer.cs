namespace GestAcaGUIAnd
{
    partial class MirarTC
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
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            startDateTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            endDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            teachingDayDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            courseDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            classroomDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            taughtCourseBindingSource1 = new BindingSource(components);
            taughtCourseBindingSource = new BindingSource(components);
            ChooseOne = new Label();
            BuElegido = new Button();
            BuCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)taughtCourseBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)taughtCourseBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, startDateTimeDataGridViewTextBoxColumn, endDateDataGridViewTextBoxColumn, teachingDayDataGridViewTextBoxColumn, courseDataGridViewTextBoxColumn, classroomDataGridViewTextBoxColumn });
            dataGridView1.DataSource = taughtCourseBindingSource1;
            dataGridView1.Location = new Point(12, 110);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(826, 186);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.MinimumWidth = 6;
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.Width = 125;
            // 
            // startDateTimeDataGridViewTextBoxColumn
            // 
            startDateTimeDataGridViewTextBoxColumn.DataPropertyName = "StartDateTime";
            startDateTimeDataGridViewTextBoxColumn.HeaderText = "StartDateTime";
            startDateTimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            startDateTimeDataGridViewTextBoxColumn.Name = "startDateTimeDataGridViewTextBoxColumn";
            startDateTimeDataGridViewTextBoxColumn.Width = 125;
            // 
            // endDateDataGridViewTextBoxColumn
            // 
            endDateDataGridViewTextBoxColumn.DataPropertyName = "EndDate";
            endDateDataGridViewTextBoxColumn.HeaderText = "EndDate";
            endDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            endDateDataGridViewTextBoxColumn.Name = "endDateDataGridViewTextBoxColumn";
            endDateDataGridViewTextBoxColumn.Width = 125;
            // 
            // teachingDayDataGridViewTextBoxColumn
            // 
            teachingDayDataGridViewTextBoxColumn.DataPropertyName = "TeachingDay";
            teachingDayDataGridViewTextBoxColumn.HeaderText = "TeachingDay";
            teachingDayDataGridViewTextBoxColumn.MinimumWidth = 6;
            teachingDayDataGridViewTextBoxColumn.Name = "teachingDayDataGridViewTextBoxColumn";
            teachingDayDataGridViewTextBoxColumn.Width = 125;
            // 
            // courseDataGridViewTextBoxColumn
            // 
            courseDataGridViewTextBoxColumn.DataPropertyName = "Course";
            courseDataGridViewTextBoxColumn.HeaderText = "Course";
            courseDataGridViewTextBoxColumn.MinimumWidth = 6;
            courseDataGridViewTextBoxColumn.Name = "courseDataGridViewTextBoxColumn";
            courseDataGridViewTextBoxColumn.Width = 125;
            // 
            // classroomDataGridViewTextBoxColumn
            // 
            classroomDataGridViewTextBoxColumn.DataPropertyName = "Classroom";
            classroomDataGridViewTextBoxColumn.HeaderText = "Classroom";
            classroomDataGridViewTextBoxColumn.MinimumWidth = 6;
            classroomDataGridViewTextBoxColumn.Name = "classroomDataGridViewTextBoxColumn";
            classroomDataGridViewTextBoxColumn.Width = 125;
            // 
            // taughtCourseBindingSource1
            // 
            taughtCourseBindingSource1.DataSource = typeof(GestAca.Entities.TaughtCourse);
            // 
            // taughtCourseBindingSource
            // 
            taughtCourseBindingSource.DataSource = typeof(GestAca.Entities.TaughtCourse);
            // 
            // ChooseOne
            // 
            ChooseOne.AutoSize = true;
            ChooseOne.Location = new Point(80, 52);
            ChooseOne.Name = "ChooseOne";
            ChooseOne.Size = new Size(83, 20);
            ChooseOne.TabIndex = 1;
            ChooseOne.Text = "Elige a uno";
            // 
            // BuElegido
            // 
            BuElegido.Location = new Point(573, 398);
            BuElegido.Name = "BuElegido";
            BuElegido.Size = new Size(94, 29);
            BuElegido.TabIndex = 2;
            BuElegido.Text = "Aceptar";
            BuElegido.UseVisualStyleBackColor = true;
            BuElegido.Click += buttonChosen_Click;
            // 
            // BuCerrar
            // 
            BuCerrar.Location = new Point(698, 398);
            BuCerrar.Name = "BuCerrar";
            BuCerrar.Size = new Size(94, 29);
            BuCerrar.TabIndex = 3;
            BuCerrar.Text = "Cancelar";
            BuCerrar.UseVisualStyleBackColor = true;
            BuCerrar.Click += buttonExit_Click;
            // 
            // MirarTC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1096, 495);
            Controls.Add(BuCerrar);
            Controls.Add(BuElegido);
            Controls.Add(ChooseOne);
            Controls.Add(dataGridView1);
            Name = "MirarTC";
            Text = "Lista de cursos a impartir (TC)";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)taughtCourseBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)taughtCourseBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void BuCerrar_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource taughtCourseBindingSource;
        private BindingSource taughtCourseBindingSource1;
        private Label ChooseOne;
        private Button BuElegido;
        private Button BuCerrar;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn startDateTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn endDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn teachingDayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn courseDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn classroomDataGridViewTextBoxColumn;
    }
}