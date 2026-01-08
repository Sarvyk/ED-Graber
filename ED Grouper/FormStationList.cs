using ED_Grouper.DopClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace ED_Grouper
{
    public partial class FormStationList : Form
    {
        public FormStationList(List<Product> pList)
        {
            InitializeComponent();
            SortableBindingList<Product> binding = new SortableBindingList<Product>();
            EditColumns editColumns = new EditColumns(dgvStations);
            editColumns.EditColumnsOutPutDataOnStationList();
            foreach (Product Prod in pList)
            {
                binding.Add(Prod);
            }
            dgvStations.AutoGenerateColumns = false;
            dgvStations.DataSource = binding;
        }

        private void dgvStations_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            NumberFormatInfo NumberFormat = new CultureInfo(CultureInfo.CurrentCulture.Name).NumberFormat;
            NumberFormat.NumberDecimalDigits = 0;
            NumberFormat.NumberDecimalSeparator = " ";
            NumberFormat.NumberGroupSizes = new int[] { 3 };
            if (e.ColumnIndex == 3)
            {
                e.Value = ((Int32)e.Value).ToString("N", NumberFormat) + " св.с";
            }
            else if(e.ColumnIndex == 5)
            {
                e.Value = ((Int32)e.Value).ToString("N", NumberFormat) + " тонн";
            }
            else if (e.ColumnIndex == 6)
            {
                e.Value = ((Int32)e.Value).ToString("N", NumberFormat) + " Кр.";
            }
        }
    }
}
