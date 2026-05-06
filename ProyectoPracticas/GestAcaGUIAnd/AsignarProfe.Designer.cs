namespace GestAcaGUIAnd
{
    partial class AsignarProfe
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
            VerTCButon = new Button();
            MirarTC = new Label();
            bindingSource1 = new BindingSource(components);
            taughtCourseBindingSource = new BindingSource(components);
            VerProfeLista = new Label();
            ElegidoTC = new Label();
            ChosenTeacher = new Label();
            VerProfeButon = new Button();
            AceptarButon = new Button();
            CancelarButon = new Button();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)taughtCourseBindingSource).BeginInit();
            SuspendLayout();
            // 
            // VerTCButon
            // 
            VerTCButon.Location = new Point(338, 86);
            VerTCButon.Name = "VerTCButon";
            VerTCButon.Size = new Size(94, 29);
            VerTCButon.TabIndex = 0;
            VerTCButon.Text = "Ver";
            VerTCButon.UseVisualStyleBackColor = true;
            VerTCButon.Click += verTC_Click;
            // 
            // MirarTC
            // 
            MirarTC.AutoSize = true;
            MirarTC.Location = new Point(86, 90);
            MirarTC.Name = "MirarTC";
            MirarTC.Size = new Size(171, 20);
            MirarTC.TabIndex = 1;
            MirarTC.Text = "Mirar TaughtCourse data";
            // 
            // taughtCourseBindingSource
            // 
            taughtCourseBindingSource.DataSource = typeof(GestAca.Entities.TaughtCourse);
            // 
            // VerProfeLista
            // 
            VerProfeLista.AutoSize = true;
            VerProfeLista.Location = new Point(86, 197);
            VerProfeLista.Name = "VerProfeLista";
            VerProfeLista.Size = new Size(183, 20);
            VerProfeLista.TabIndex = 2;
            VerProfeLista.Text = "Ver Profesores disponibles";
            // 
            // ElegidoTC
            // 
            ElegidoTC.AutoSize = true;
            ElegidoTC.Location = new Point(86, 146);
            ElegidoTC.Name = "ElegidoTC";
            ElegidoTC.Size = new Size(149, 20);
            ElegidoTC.TabIndex = 3;
            ElegidoTC.Text = "Ha elegido el curso : ";
            ElegidoTC.Click += label2_Click;
            // 
            // ChosenTeacher
            // 
            ChosenTeacher.AutoSize = true;
            ChosenTeacher.Location = new Point(86, 250);
            ChosenTeacher.Name = "ChosenTeacher";
            ChosenTeacher.Size = new Size(168, 20);
            ChosenTeacher.TabIndex = 4;
            ChosenTeacher.Text = "Ha elegido profesor/a : ";
            // 
            // VerProfeButon
            // 
            VerProfeButon.Location = new Point(338, 197);
            VerProfeButon.Name = "VerProfeButon";
            VerProfeButon.Size = new Size(94, 29);
            VerProfeButon.TabIndex = 5;
            VerProfeButon.Text = "Ver";
            VerProfeButon.UseVisualStyleBackColor = true;
            VerProfeButon.Click += verprofebuton_Click;
            // 
            // AceptarButon
            // 
            AceptarButon.Location = new Point(482, 365);
            AceptarButon.Name = "AceptarButon";
            AceptarButon.Size = new Size(94, 29);
            AceptarButon.TabIndex = 6;
            AceptarButon.Text = "Aceptar";
            AceptarButon.UseVisualStyleBackColor = true;
            AceptarButon.Click += accept_Click;
            // 
            // CancelarButon
            // 
            CancelarButon.Location = new Point(612, 365);
            CancelarButon.Name = "CancelarButon";
            CancelarButon.Size = new Size(94, 29);
            CancelarButon.TabIndex = 7;
            CancelarButon.Text = "Cancelar";
            CancelarButon.UseVisualStyleBackColor = true;
            CancelarButon.Click += exit_Click;
            // 
            // AsignarProfe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(CancelarButon);
            Controls.Add(AceptarButon);
            Controls.Add(VerProfeButon);
            Controls.Add(ChosenTeacher);
            Controls.Add(ElegidoTC);
            Controls.Add(VerProfeLista);
            Controls.Add(MirarTC);
            Controls.Add(VerTCButon);
            Name = "AsignarProfe";
            Text = "AsignarProfe";
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)taughtCourseBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button VerTCButon;
        private Label MirarTC;
        private BindingSource bindingSource1;
        private BindingSource taughtCourseBindingSource;
        private Label VerProfeLista;
        private Label ElegidoTC;
        private Label ChosenTeacher;
        private Button VerProfeButon;
        private Button AceptarButon;
        private Button CancelarButon;
    }
}