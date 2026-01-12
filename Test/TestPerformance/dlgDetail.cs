using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestPerformance
{
    public partial class dlgDetail : Form
    {
        public dlgDetail(List<TimeTask> timeTasks)
        {
            InitializeComponent();

            var bindingSource = new BindingSource();
            
            bindingSource.DataSource = new BindingList<TimeTask>(timeTasks);
            dataGridView1.DataSource = bindingSource;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            var lastCol = dataGridView1.Columns[dataGridView1.Columns.Count - 1];
            lastCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        }
    }
}
