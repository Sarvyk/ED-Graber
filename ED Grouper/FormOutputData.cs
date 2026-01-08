using ED_Grouper.DopClasses;
using ED_Grouper.Enums;
using ED_Grouper.ProductClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace ED_Grouper
{
    public partial class FormOutputData : Form
    {
        Graber graber = new Graber();
        public FormOutputData()
        {
            InitializeComponent();
            graber = new Graber(this);
            graber.ReadXml();
            dgvTable.AutoGenerateColumns = false;
            FillTable();
        }
        private void FillTable()
        {
            foreach (Product product in graber.ListProd)//заполняем список материалов
            {
                if (!clbProduct.Items.Contains(product.Name))
                    clbProduct.Items.Add(product.Name);
                else
                    continue;
            }
            Bind(graber.ListProd);
        }

        private void clbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (clbProduct.CheckedItems.Count > 0)
            {
                PrintStation.Visible = true;
            }
            else
            {
                PrintStation.Visible = false;
            }

            BlockUI(true);
            if (clbProduct.CheckedItems.Count != 0)
            {
                graber.GetStationWithoutFullData(clbProduct.CheckedItems.Cast<string>().ToList());
                Bind(graber.ProductWithMassProduct, clbProduct.CheckedItems.Cast<string>().ToList());
            }
            else
                Bind(graber.ListProd);
        }
        private void BlockUI(bool enabled)
        {
            foreach (Control cn in this.Controls)
            {
                cn.Enabled = enabled;
            }
        }
        private void Bind(ListProduct list,List<string> productNameList = null)
        {
            SortableBindingList<Product> Binding = new SortableBindingList<Product>();
            EditColumns bindingClass = new EditColumns(dgvTable);
            if(productNameList != null)
                bindingClass.EditColumnsOutPutDataEditing();
            else
                bindingClass.EditColumnsOutPutDataFull();
            foreach (Product Prod in list)
            {
                if (productNameList != null)
                {
                    bool ProductFound = false;
                    foreach (string productName in productNameList)
                    {
                        if (Prod.ListProduct.Contains(productName))
                            ProductFound = true;
                        else
                        {
                            ProductFound = false;
                            break;
                        }
                    }
                    if (ProductFound)
                    {
                        Binding.Add(Prod);
                    }
                }
                else
                {
                    Binding.Add(Prod);
                }
            }
            dgvTable.DataSource = Binding;
            gbListProduct.Text = $@"Список товаров:{Binding.Count}";
        }
        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            switch (((ToolStripMenuItem)sender).Name)
            {
                case "CopySystem":
                    Clipboard.SetText(dgvTable.SelectedRows[0].Cells["System"].Value.ToString());
                    break;
                case "PrintStation":
                    FormStationList StationList = new FormStationList(((Product)dgvTable.SelectedRows[0].DataBoundItem).Products);
                    this.Visible = false;
                    StationList.ShowDialog();
                    this.Visible = true;
                    break;
            }
        }

        private void dgvTable_DataSourceChanged(object sender, EventArgs e)
        {
            BlockUI(true);
        }

        private void clbProduct_DoubleClick(object sender, EventArgs e)
        {
            return;
        }

        private async void btnUpdateData_Click(object sender, EventArgs e)
        {
            if(tbSystem.Text.Trim() == "")
            {
                MessageBox.Show("Чел, название системы то введи, а то как я тебе искать буду?","Не введено название системы",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            BlockUI(false);
            File.Delete(Environment.CurrentDirectory + @"\Data.xml");
            clbProduct.Items.Clear();
            dgvTable.Rows.Clear();
            btnUpdateData.TextAlign = ContentAlignment.MiddleLeft;
            btnUpdateData.Size = new Size(150,23);
            await graber.LoadData();
            btnUpdateData.TextAlign = ContentAlignment.MiddleCenter;
            btnUpdateData.Size = new Size(106, 23);
            FillTable();
            BlockUI(true);
        }
        public void UpdateBtnName_UpdateData(bool enable,string counter = "")
        {
            //btnUpdateData.Enabled = enable;
            if (counter != "")
                btnUpdateData.Text = $"Обновить данные{counter}";
            else btnUpdateData.Text = "Обновить данные";
        }
        System.Timers.Timer timer = new System.Timers.Timer(2000);
        private void tbSearchProduct_TextChanged(object sender, EventArgs e)
        {
            timer.Stop();
            timer.Elapsed -= StartSearch;
            timer.AutoReset = false;
            timer.Elapsed += StartSearch;
            timer.Start();
        }
        private void StartSearch(Object soursce, ElapsedEventArgs e)
        {
            if (tbSearchProduct.Text.Trim() == "")
                return;
            this.Invoke(new Action(() =>
            {
                BlockUI(false);
            }));
            for (int i = 0; i < clbProduct.Items.Count; i++)
            {
                if (clbProduct.Items[i].ToString().Contains(tbSearchProduct.Text))
                {
                    this.Invoke(new Action(() =>
                    {
                        clbProduct.SetSelected(i, true);
                    }));
                }
            }
            this.Invoke(new Action(() =>
            {
                BlockUI(true);
            }));
        }
        private void btnClearSelected_Click(object sender, EventArgs e)
        {
            clbProduct.SelectedIndexChanged -= clbProduct_SelectedIndexChanged;
            for(int i = 0;i<clbProduct.Items.Count;i++)
            {
                clbProduct.SetItemChecked(i, false);
            }
            Bind(graber.ListProd);
            clbProduct.SelectedIndexChanged += clbProduct_SelectedIndexChanged;
        }
        public string GetMainSystemName()
        {
            string Name = Regex.Replace(tbSystem.Text.Trim(), @"(\s{2,})|(\s{1})", "+");
            return Name;
        }

        private void dgvTable_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            NumberFormatInfo NumberFormat = new CultureInfo(CultureInfo.CurrentCulture.Name).NumberFormat;
            NumberFormat.NumberDecimalDigits = 0;
            NumberFormat.NumberDecimalSeparator = " ";
            NumberFormat.NumberGroupSizes = new int[] { 3 };
            if (dgvTable.ColumnCount == 10)
            {
                if (e.ColumnIndex == 5)
                {
                    e.Value = ((Int32)e.Value).ToString("N", NumberFormat) + " св.с";
                }
                if (e.ColumnIndex == 6)
                {
                    e.Value = e.Value + " св.л";
                }
                else if (e.ColumnIndex == 7)
                {
                    e.Value = ((Int32)e.Value).ToString("N", NumberFormat) + " тонн";
                }
                else if (e.ColumnIndex == 8)
                {
                    e.Value = ((Int32)e.Value).ToString("N", NumberFormat) + " Кр.";
                }
            }
        }
    }
}
