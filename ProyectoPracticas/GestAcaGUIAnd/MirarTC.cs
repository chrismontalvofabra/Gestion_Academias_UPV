using GestAca.Entities;
using GestAca.Services;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestAcaGUIAnd
{
    public partial class MirarTC : GestAcaFormBase
    {
        private AsignarProfe asignProfe;

        public MirarTC(IGestAcaService service, AsignarProfe asignProfe) : base(service)
        {
            InitializeComponent();
            this.asignProfe = asignProfe;
            LoadData();
        }

        public void LoadData()
        {
            ICollection<TaughtCourse> tcourses = service.FindAllTaughtCourses();


            //Cargar TC datos
            dataGridView1.DataSource = tcourses;

            //Redimensionar datagridview
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            BuElegido.Enabled = dataGridView1.SelectedRows.Count > 0;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonChosen_Click(object sender, EventArgs e)
        {
            //Obtener dato de TC
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string selectedCourse = dataGridView1.SelectedRows[0].Cells["courseDataGridViewTextBoxColumn"].Value.ToString();
                string selectedId = dataGridView1.SelectedRows[0].Cells["idDataGridViewTextBoxColumn"].Value.ToString();

                string selectedValue = $"{selectedCourse} con su id {selectedId}";

                //Actualizar el label
                asignProfe.UpdateSelectedCourse(selectedValue);

                //cerrar ventana
                this.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
