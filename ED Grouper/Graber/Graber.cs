using ED_Grouper;
using ED_Grouper.Enums;
using ED_Grouper.ProductClasses;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace ED_Grouper
{
    public class Graber
    {
        public Graber()
        {}
        public Graber(FormOutputData frm)
        {
            Frm = frm;
        }
        private FormOutputData Frm;
        HttpClient HTTPClient = new HttpClient();
        Dictionary<int,string> ProductIDs = new Dictionary<int, string>();
        public ListProduct ListProd = new ListProduct();
        public ListProduct ProductWithMassProduct = new ListProduct();
        Random RndTimeDelay = new Random();
        async public Task LoadData()
        {
            HttpResponseMessage Response = await HTTPClient.GetAsync(@"https://inara.cz/elite/commodities/?setlanguage=5");
            string ContentHTML = await Response.Content.ReadAsStringAsync();
            await Task.Delay(1000);
            if (Response.IsSuccessStatusCode & !ContentHTML.Contains("If you believe this is an error"))
            {
                SetProductIDs(ContentHTML);
                int Count = 0;
                string MainSystemName = Frm.GetMainSystemName();
                bool Success = true;
                foreach (KeyValuePair<int, string> keyValue in ProductIDs)
                {
                    Response = await HTTPClient.GetAsync($@"https://inara.cz/elite/commodities/?formbrief=1&pi1=1&pa1%5B%5D={keyValue.Key}&ps1={MainSystemName}&pi10=3&pi11=0&pi3=1&pi9=0&pi4=0&pi14=0&pi5=720&pi12=0&pi7=0&pi8=0&pi13=0");
                    await Task.Delay(1000);
                    ContentHTML = await Response.Content.ReadAsStringAsync();
                    if (ContentHTML.Contains("Неизвестные координаты"))
                    {
                        MessageBox.Show("Инара выдала, что такой системы не нашла. Проверь название и попробуй снова. Не забудь, что на инаре стоит ограничение по запросам и рано или поздно инара забанит тебя на несколько часов!","Не известная система",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        Success = false;
                        break;
                    }
                    GetProductFromHTML(ContentHTML, keyValue.Value);
                    await Expectation(Count);
                    Count++;
                }
                if(Success)
                    WriteXml();
            }
            else
            {
                MessageBox.Show("Ошибка запроса");
            }
        }
        private async Task Expectation(int i)
        {
            double Percent = (double)i / ProductIDs.Count * 100;
            Frm.UpdateBtnName_UpdateData(false,$":{Percent.ToString("0.00")}%");
            await Task.Delay(1000);
        }
        private void SetProductIDs(string contentHTML)
        {
            string ItemsBlock = Regex.Match(contentHTML, @"<select.+?id=""tokenizeitems"".+?></select>").ToString();
            ItemsBlock = ItemsBlock.Remove(0, ItemsBlock.IndexOf("<option"))
                .Replace("</select>","")
                .Replace("/option>","")
                .Replace("<option value=","")
                .Replace("\"","");
            string[] tmpMass = ItemsBlock.Split(new char[] {'>','<' });
            for(int i = 0;i<tmpMass.Length;i++)
            {
                if (i % 2 != 0)
                    ProductIDs.Add(Convert.ToInt32(tmpMass[i - 1].Trim()), tmpMass[i]);
            }
        }
        private void GetProductFromHTML(string contentHTML, string productName)
        {
            if (contentHTML.Contains("Товары не обнаружены"))
                return;
            try
            {
                contentHTML = contentHTML.Remove(0, contentHTML.IndexOf(@"<tbody>"));
                contentHTML = contentHTML.Remove(contentHTML.IndexOf("<div class=\"notice notice0")).Replace("</table>", "").Replace("<tbody>", "").Replace("</tbody>", "");
                HtmlDocument HtmlDoc = new HtmlDocument();
                HtmlDoc.LoadHtml(contentHTML);
                HtmlNode RootNode = HtmlDoc.DocumentNode;
                foreach (HtmlNode TRNode in RootNode.ChildNodes)
                {
                    Product Prod = new Product();
                    int i = 0;
                    foreach (HtmlNode TDNode in TRNode.ChildNodes)
                    {
                        i++;
                        Prod.Name = productName;
                        switch (i)
                        {
                            case 1:
                                Prod.TypeStation = DefineTypeStation(TDNode.ChildNodes["a"].ChildNodes[0].ChildNodes["div"]);
                                Prod.Station = TDNode.ChildNodes["a"].ChildNodes[0].InnerText.Replace("|", "").Trim();
                                Prod.System = TDNode.ChildNodes["a"].ChildNodes[1].InnerText.Trim();
                                break;
                            case 2:
                                Prod.Landing = GetParseLanding(TDNode.ChildNodes[0].InnerText.Trim());
                                break;
                            case 3:
                                if (TDNode.Attributes["data-order"].Value != "-" || TDNode.Attributes["data-order"].Value != "")
                                    Prod.LS = Int32.Parse(TDNode.Attributes["data-order"].Value);
                                else
                                    Prod.LS = null;
                                break;
                            case 4:
                                Prod.LY = Math.Round(double.Parse(TDNode.Attributes["data-order"].Value.Replace(".", ",")), 2);
                                break;
                            case 5:
                                Prod.ProductQuantity = Int32.Parse(TDNode.Attributes["data-order"].Value);
                                break;
                            case 6:
                                Prod.Price = Int32.Parse(TDNode.Attributes["data-order"].Value);
                                break;
                            case 7:
                                Prod.LastUpdate = TDNode.InnerText.Trim();
                                break;
                        }
                    }
                    ListProd.Add(Prod);
                }
            }catch(Exception ex)
            {
                MessageBox.Show($"Ошибка парсинга строки по материалу:{productName}","Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private TypeStation DefineTypeStation(HtmlNode node)
        {
            string NodeValue = node.Attributes["style"].Value;
            string NumStation = NodeValue.Substring(NodeValue.IndexOf("background-position:")).Replace("background-position:", "").Replace("px 0px;", "").Trim();
            if(NumStation == "-156"|| NumStation == "-13"|| NumStation == "-169"|| NumStation == "-260")
            {
                return TypeStation.SpacePort;
            }
            else if(NumStation == "-39")
            {
                return TypeStation.Outpost;
            }
            else if(NumStation == "-182"|| NumStation == "-780")
            {
                return TypeStation.Planetary_Station;
            }
            else if(NumStation == "-507")
            {
                return TypeStation.FleetCarrier;
            }
            else
                return TypeStation.Unknown;
        }
        private Landing GetParseLanding(string landingStr)
        {
            switch(landingStr)
            {
                case "S":
                    return Landing.Small;
                case "M":
                    return Landing.Average;
                case "L":
                    return Landing.Large;
                case "Small":
                    return Landing.Small;
                case "Average":
                    return Landing.Average;
                case "Large":
                    return Landing.Large;
                default:
                    return Landing.Unknown;
            }
        }
        private TypeStation GetParseTypeStation(string typeStation)
        {
            switch (typeStation)
            {
                case "SpacePort":
                    return TypeStation.SpacePort;
                case "FleetCarrier":
                    return TypeStation.FleetCarrier;
                case "Outpost":
                    return TypeStation.Outpost;
                case "Planetary_Station":
                    return TypeStation.Planetary_Station;
                default:
                    return TypeStation.Unknown;
            }
        }
        public void WriteXml()
        {
            if (File.Exists(Environment.CurrentDirectory + @"\" + "Data.xml"))
            {
                File.Delete(Environment.CurrentDirectory + @"\" + "Data.xml");
            }
            using (XmlWriter Writer = XmlWriter.Create(Environment.CurrentDirectory + @"\" + "Data.xml"))
            {
                Writer.WriteStartDocument();
                Writer.WriteStartElement("Products");
                foreach (Product product in ListProd)
                {
                    Writer.WriteStartElement("Product");
                    Writer.WriteAttributeString("Name", product.Name);
                    Writer.WriteElementString("Station", product.Station);
                    Writer.WriteElementString("TypeStation", product.TypeStation.ToString());
                    Writer.WriteElementString("System", product.System);
                    Writer.WriteElementString("LandingPad", product.Landing.ToString());
                    Writer.WriteElementString("LS", product.LS.ToString());
                    Writer.WriteElementString("LY", product.LY.ToString());
                    Writer.WriteElementString("ProductQuantity", product.ProductQuantity.ToString());
                    Writer.WriteElementString("Price", product.Price.ToString());
                    Writer.WriteElementString("LastUpdate", product.LastUpdate);
                    Writer.WriteEndElement();
                }
                Writer.WriteEndElement();
                Writer.WriteEndDocument();
            }
        }
        public void GetStationWithoutFullData(List<string> productNames)
        {
            ProductWithMassProduct.Clear();
            List<string> Systems = new List<string>();
            foreach (Product Product in ListProd)
            {//Записываем все системы без дублирования
                if (Systems.Contains(Product.System))
                {
                    continue;
                }
                else
                {
                    foreach (string ProdName in productNames)
                    {
                        if (Product.Name == ProdName)
                        {
                            Systems.Add(Product.System);
                            break;
                        }
                    }
                }
            }
            foreach (string system in Systems)
            {
                foreach (Product product in ListProd)
                {//Собираем данные о всех системах без дублей, чтобы потом записать в них список товаров
                    if (product.System == system)
                    {
                        ProductWithMassProduct.Add(new Product("", "", product.TypeStation, product.System, Landing.Unknown, null, product.LY, null, null, ""));
                        break;
                    }
                }
            }
                    int count = 0;
            foreach (string productName in productNames)
                foreach (Product productWithMass in ProductWithMassProduct)
                {//Находим совпадение по системе и заносим в product, где такая же система
                    foreach (Product product in ListProd)
                    {
                        if (product.System == productWithMass.System && product.Name == productName)
                        {
                            productWithMass.AddNewToList(product);
                            if (product.Name == "Титан")
                                count++;
                        }
                    }
                }
        }
        public void ReadXml()
        {
            if (!File.Exists(Environment.CurrentDirectory + @"\" + "Data.xml") && Frm != null)
            {
                return;
            }
            else if (!File.Exists(Environment.CurrentDirectory + @"\" + "Data.xml"))
                return;
            Product product = null;
            using (XmlReader Reader = XmlReader.Create(Environment.CurrentDirectory + @"\" + "Data.xml"))
            {
                while (Reader.Read())
                {
                    if (Reader.NodeType == XmlNodeType.Element && Reader.Name == "Product")
                    {
                        product = new Product();
                        product.Name = (Reader.GetAttribute("Name"));
                        while (!Reader.EOF)
                        {
                            if (Reader.NodeType == XmlNodeType.Element)
                            {
                                switch (Reader.Name)
                                {
                                    case "TypeStation":
                                        product.TypeStation = GetParseTypeStation(Reader.ReadElementContentAsString());
                                        break;
                                    case "Station":
                                        product.Station = Reader.ReadElementContentAsString();
                                        break;
                                    case "System":
                                        product.System = Reader.ReadElementContentAsString();
                                        break;
                                    case "LandingPad":
                                        product.Landing = GetParseLanding(Reader.ReadElementContentAsString());
                                        break;
                                    case "LS":
                                        string Str = Reader.ReadElementContentAsString();//Int32.Parse(Reader.ReadElementContentAsString());
                                        if (Str == "")
                                            product.LS = null;
                                        else
                                            product.LS = Int32.Parse(Str);
                                        break;
                                    case "LY":
                                        product.LY = double.Parse(Reader.ReadElementContentAsString());
                                        break;
                                    case "ProductQuantity":
                                        product.ProductQuantity = Int32.Parse(Reader.ReadElementContentAsString());
                                        break;
                                    case "Price":
                                        product.Price = Int32.Parse(Reader.ReadElementContentAsString());
                                        break;
                                    case "LastUpdate":
                                        product.LastUpdate = Reader.ReadElementContentAsString();
                                        break;
                                    default:
                                        Reader.Read();
                                        break;
                                }
                            }
                            else if (Reader.NodeType == XmlNodeType.EndElement && Reader.Name == "Product")
                            {
                                ListProd.Add(product);
                               break;
                            }
                        }
                    }
                }
            }
        }
    }
}
