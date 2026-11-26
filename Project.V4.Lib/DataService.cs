using System.Text;

namespace Project.V4.Lib
{
    public class DataService
    {
        // Работа с диаграммой, словарь с жанрами
        public Dictionary<string,int> DiagData(string[][] data)
        {
            int rows = data.GetUpperBound(0)+1;
            int columns = data.Length / rows;

            string[] ganr = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                ganr[i] = data[i][3];
            }

            Dictionary<string,int> res = new Dictionary<string,int>();
            foreach (string word in ganr)
            {
                if (res.ContainsKey(word))
                {
                    res[word]++;
                }
                else
                {
                    res[word] = 1;
                }
            }
            return res;
        }
        // Работа с сохранением нового архива
        public void SaveArrayToCsv(string[][] books, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                for (int i = 0; i < books.Length; i++)
                {
                    string line = string.Join(";", books[i]);
                    writer.WriteLine(line);
                }
            }
        }
    }
}
