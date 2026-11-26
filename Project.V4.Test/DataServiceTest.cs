using System.IO;
using Project.V4.Lib;
namespace Project.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            string path = @"C:\Users\Арина\source\repos\Tyuiu.PolyakovaAB.Sprint7\Project.V4\bin\Debug\net8.0-windows\InPutFileProject.V4.csv";
            FileInfo fileInfo = new FileInfo(path);
            bool ex = File.Exists(path);

            Assert.IsTrue(ex);
        }
    }
}
