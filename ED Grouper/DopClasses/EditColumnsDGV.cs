using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ED_Grouper.DopClasses
{
    public class EditColumns
    {
        private DataGridView Dgv;
        public EditColumns(DataGridView dgv) { Dgv = dgv; }
        public void EditColumnsOutPutDataFull()
        {
            Dgv.Columns.Clear();
            SetColumn("Name","Название товара");
            SetColumn("Station", "Станция");
            SetColumn("TypeStation", "Тип станции");
            SetColumn("System", "Система");
            SetColumn("Landing", "Посадочная площадка");
            SetColumn("LS", "РАСТ. ДО. СТ.");
            SetColumn("LY", "РАСТ. ДО. СИСТЕМЫ");
            SetColumn("ProductQuantity", "Количество товара");
            SetColumn("Price", "Цена");
            SetColumn("LastUpdate", "Обновлено на момент загрузки");
            DataGridViewCellStyle DGVStyleCell = new DataGridViewCellStyle();
            DGVStyleCell.BackColor = Color.FromArgb(255, 192, 255, 192);
            Dgv.Columns[4].DefaultCellStyle = DGVStyleCell;
            Dgv.Columns[5].DefaultCellStyle = DGVStyleCell;
            Dgv.Columns[6].DefaultCellStyle = DGVStyleCell;
            Dgv.Columns[7].DefaultCellStyle = DGVStyleCell;
        }
        public void EditColumnsOutPutDataEditing()
        {
            Dgv.Columns.Clear();
            SetColumn("System", "Система");
            SetColumn("LY", "РАСТ. ДО. СИСТЕМЫ");
            SetColumn("Count", "Количество");
            DataGridViewCellStyle DGVStyleCell = new DataGridViewCellStyle();
            DGVStyleCell.BackColor = Color.FromArgb(255, 192, 255, 192);
            Dgv.Columns[2].DefaultCellStyle = DGVStyleCell;
        }
        public void EditColumnsOutPutDataOnStationList()
        {
            Dgv.Columns.Clear();
            SetColumn("Name", "Название товара");
            SetColumn("Station", "Станция");
            SetColumn("TypeStation", "Тип станции");
            SetColumn("LS", "РАСТ. ДО. СТ.");
            SetColumn("Landing", "Посадочная площадка");
            SetColumn("ProductQuantity", "Количество товара");
            SetColumn("Price", "Цена");
            DataGridViewCellStyle DGVStyleCell = new DataGridViewCellStyle();
            DGVStyleCell.BackColor = Color.FromArgb(255, 192, 255, 192);
            Dgv.Columns[3].DefaultCellStyle = DGVStyleCell;
            Dgv.Columns[4].DefaultCellStyle = DGVStyleCell;
            Dgv.Columns[5].DefaultCellStyle = DGVStyleCell;
        }
        public void SetColumn(string dataPropertyNamem, string headerText)
        {
            Dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = dataPropertyNamem, // Связь с полем "Name"
                HeaderText = headerText,
                Name = dataPropertyNamem
            });
        }
    }
}
