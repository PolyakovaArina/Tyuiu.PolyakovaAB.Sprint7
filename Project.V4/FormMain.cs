using Project.V4.Lib;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
namespace Project.V4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            // пока не добавили книгу
            labelNameBook_PAV.Visible = false;
            labelNameData_PAV.Visible = false;
            labelNameGenre_PAV.Visible = false;
            labelNamePubl_PAV.Visible = false;
            labelNameWritter_PAV.Visible = false;

            textBoxNameBook_PAV.Visible = false;
            textBoxNameData_PAV.Visible = false;
            textBoxNameGenre_PAV.Visible = false;
            textBoxNameWritter_PAV.Visible = false;
            textBoxNamePubl_PAV.Visible = false;

            buttonSaveBoook_PAV.Visible = false;

            buttonShawDiagram_PAV.Enabled = false;
            buttonLoadBook_PAV.Enabled = false;

            // пока не удалили книгу
            labelDelData_PAV.Visible = false;
            labelDelGerne_PAV.Visible = false;
            labelDelName_PAV.Visible = false;
            labelDelPubl_PAV.Visible = false;
            labelDelWritter_PAV.Visible = false;

            textBoxDelData_PAV.Visible = false;
            textBoxDelGerne_PAV.Visible = false;
            textBoxDelName_PAV.Visible = false;
            textBoxDelPubl_PAV.Visible = false;
            textBoxDelWritter_PAV.Visible = false;

            buttonDelBook_PAV.Enabled = false;
            buttonPressToDel_PAV.Visible = false;

            buttonSaveAArchive_PAV.Enabled = false;
        }

        public string[][] books;
        public string filePath;
        // Работа с отображением имеющихмя книг
        private void buttonInPutBooks_PAV_Click(object sender, EventArgs e)
        {
            filePath = $@"C:\Users\Арина\source\repos\Tyuiu.PolyakovaAB.Sprint7\Project.V4\bin\Debug\net8.0-windows\InPutFileProject.V4.csv";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл не найден!");
                return;
            }

            textBoxLookBooks_PAV.Clear();


            string[] allfile = File.ReadAllLines(filePath, Encoding.Default);
            books = new string[allfile.Length][];

            for (int i = 0; i < allfile.Length; i++)
            {
                string[] parts = allfile[i].Split(',', ';');
                for (int j = 0; j < parts.Length; j++)
                {
                    parts[j] = parts[j].Trim();
                }
                books[i] = parts;
            }

            for (int i = 0; i < books.Length; i++)
            {
                string book = "";
                book = Convert.ToString(i + 1) + ". ";
                for (int j = 0; j < books[i].Length; j++)
                {
                    if (j != 4)
                    {
                        book += books[i][j] + " / ";
                    }
                    else
                    {
                        book += books[i][j];
                    }
                }
                textBoxLookBooks_PAV.AppendText(book + Environment.NewLine);

                buttonShawDiagram_PAV.Enabled = true;
                buttonLoadBook_PAV.Enabled = true;
                buttonDelBook_PAV.Enabled = true;
                buttonSaveAArchive_PAV.Enabled = true;

            }
        }

        // Работа с загрузкой новой книги
        private void buttonLoadBook_PAV_Click(object sender, EventArgs e)
        {
            labelNameBook_PAV.Visible = true;
            textBoxNameBook_PAV.Visible = true;
            buttonDelBook_PAV.Enabled = false;
        }

        private void textBoxNameBook_PAV_TextChanged(object sender, EventArgs e)
        {
            labelNameWritter_PAV.Visible = true;
            textBoxNameWritter_PAV.Visible = true;
        }

        private void textBoxNameWritter_PAV_TextChanged(object sender, EventArgs e)
        {
            labelNameData_PAV.Visible = true;
            textBoxNameData_PAV.Visible = true;
        }

        private void textBoxNameData_PAV_TextChanged(object sender, EventArgs e)
        {
            labelNameGenre_PAV.Visible = true;
            textBoxNameGenre_PAV.Visible = true;
        }

        private void textBoxNameGenre_PAV_TextChanged(object sender, EventArgs e)
        {
            labelNamePubl_PAV.Visible = true;
            textBoxNamePubl_PAV.Visible = true;
        }

        private void textBoxNamePubl_PAV_TextChanged(object sender, EventArgs e)
        {
            buttonSaveBoook_PAV.Visible = true;
        }

        private void textBoxNameData_PAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }
        private void textBoxNameGenre_PAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBoxNameWritter_PAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void textBoxNamePubl_PAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }
        private void buttonSaveBoook_PAV_Click(object sender, EventArgs e)
        {
            string[] newbook = new string[] {
                textBoxNameBook_PAV.Text,
                textBoxNameWritter_PAV.Text,
                textBoxNameData_PAV.Text,
                textBoxNameGenre_PAV.Text,
                textBoxNamePubl_PAV.Text};

            string[][] newbookapp = new string[books.Length + 1][];
            for (int i = 0; i < books.Length; i++)
            {
                newbookapp[i] = books[i];
            }
            newbookapp[newbookapp.Length - 1] = newbook;
            books = newbookapp;

            Array.Sort(books, (x, y) => string.Compare(x[0], y[0]));

            textBoxLookBooks_PAV.Clear();


            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] == null) continue;
                string rowText = string.Join("/", books[i]);
                textBoxLookBooks_PAV.AppendText((i + 1) + ". " + rowText + Environment.NewLine);
            }

            this.chartShowGernes_PAV.Series[0].Points.Clear();

            textBoxNameBook_PAV.Clear();
            textBoxNameData_PAV.Clear();
            textBoxNameGenre_PAV.Clear();
            textBoxNameWritter_PAV.Clear();
            textBoxNamePubl_PAV.Clear();

            labelNameBook_PAV.Visible = false;
            labelNameData_PAV.Visible = false;
            labelNameGenre_PAV.Visible = false;
            labelNamePubl_PAV.Visible = false;
            labelNameWritter_PAV.Visible = false;

            textBoxNameBook_PAV.Visible = false;
            textBoxNameData_PAV.Visible = false;
            textBoxNameGenre_PAV.Visible = false;
            textBoxNameWritter_PAV.Visible = false;
            textBoxNamePubl_PAV.Visible = false;

            buttonSaveBoook_PAV.Visible = false;
            buttonDelBook_PAV.Enabled = true;
        }
        // Работа с диаграммой
        private void buttonShawDiagram_PAV_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            Dictionary<string, int> genre = ds.DiagData(books);

            this.chartShowGernes_PAV.Series[0].Points.Clear();
            this.chartShowGernes_PAV.ChartAreas[0].AxisX.Title = "Жанр";
            this.chartShowGernes_PAV.ChartAreas[0].AxisY.Title = "Количество";

            foreach (var pair in genre)
            {
                this.chartShowGernes_PAV.Series[0].Points.AddXY(pair.Key, pair.Value);
            }
            this.chartShowGernes_PAV.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;


        }

        private void buttonShowInfoFile_PAV_Click(object sender, EventArgs e)
        {
            FormInfo formInfo = new FormInfo();
            formInfo.ShowDialog();
        }

        private void buttonHelpMe_PAV_Click(object sender, EventArgs e)
        {
            FormHelp formHelp = new FormHelp();
            formHelp.ShowDialog();
        }

        private void buttonShowBooksFile_PAV_Click(object sender, EventArgs e)
        {
            string filePath = $@"C:\Users\Арина\source\repos\Tyuiu.PolyakovaAB.Sprint7\Project.V4\bin\Debug\net8.0-windows\InPutFileProject.V4.csv";
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "excel.exe";
            startInfo.Arguments = $"\"{filePath}\"";
            startInfo.UseShellExecute = true;
            Process.Start(startInfo);
        }
        // Работа с удалением
        private void buttonDelBook_PAV_Click(object sender, EventArgs e)
        {
            labelDelName_PAV.Visible = true;
            textBoxDelName_PAV.Visible = true;
            buttonLoadBook_PAV.Enabled = false;
        }

        private void textBoxDelName_PAV_TextChanged(object sender, EventArgs e)
        {
            labelDelWritter_PAV.Visible = true;
            textBoxDelWritter_PAV.Visible = true;
        }

        private void textBoxDelWritter_PAV_TextChanged(object sender, EventArgs e)
        {
            labelDelData_PAV.Visible = true;
            textBoxDelData_PAV.Visible = true;
        }

        private void textBoxDelData_PAV_TextChanged(object sender, EventArgs e)
        {
            labelDelGerne_PAV.Visible = true;
            textBoxDelGerne_PAV.Visible = true;
        }

        private void textBoxDelGerne_PAV_TextChanged(object sender, EventArgs e)
        {
            labelDelPubl_PAV.Visible = true;
            textBoxDelPubl_PAV.Visible = true;
        }

        private void textBoxDelPubl_PAV_TextChanged(object sender, EventArgs e)
        {
            buttonPressToDel_PAV.Visible = true;
        }
        private void textBoxDelWritter_PAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void textBoxDelData_PAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }
        private void textBoxDelGerne_PAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void textBoxDelPubl_PAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void buttonPressToDel_PAV_Click(object sender, EventArgs e)
        {
            buttonLoadBook_PAV.Enabled = true;
            string[] delbook = new string[] {
                textBoxDelName_PAV.Text,
                textBoxDelWritter_PAV.Text,
                textBoxDelData_PAV.Text,
                textBoxDelGerne_PAV.Text,
                textBoxDelPubl_PAV.Text};

            string[][] oldbookdel = new string[books.Length - 1][];

            try
            {
                int s = 0;
                for (int i = 0; i < books.Length; i++)
                {
                    if (!books[i].SequenceEqual(delbook))
                    {
                        oldbookdel[s] = books[i];
                        s++;
                    }
                }
                books = oldbookdel;
                textBoxLookBooks_PAV.Clear();

                for (int i = 0; i < books.Length; i++)
                {
                    if (books[i] == null) continue;
                    string rowText = string.Join("/", books[i]);
                    textBoxLookBooks_PAV.AppendText((i + 1) + ". " + rowText + Environment.NewLine);
                }

            }
            catch
            {
                MessageBox.Show("Такой книги нет в архиве!");
            }

            textBoxDelData_PAV.Clear();
            textBoxDelGerne_PAV.Clear();
            textBoxDelName_PAV.Clear();
            textBoxDelPubl_PAV.Clear();
            textBoxDelWritter_PAV.Clear();

            labelDelData_PAV.Visible = false;
            labelDelGerne_PAV.Visible = false;
            labelDelName_PAV.Visible = false;
            labelDelPubl_PAV.Visible = false;
            labelDelWritter_PAV.Visible = false;

            textBoxDelData_PAV.Visible = false;
            textBoxDelGerne_PAV.Visible = false;
            textBoxDelName_PAV.Visible = false;
            textBoxDelPubl_PAV.Visible = false;
            textBoxDelWritter_PAV.Visible = false;

            buttonPressToDel_PAV.Visible = false;
            buttonLoadBook_PAV.Enabled = true;

        }
        // Работа с сохранением нового архива
        private void buttonSaveAArchive_PAV_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                ds.SaveArrayToCsv(books, filePath);
                MessageBox.Show("Архив обновлён");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}
