
using System.IO;

namespace MobileBankApp.Services
{
    class FileService
    {
        public static void SaveTransaction(string text)
        {
            File.AppendAllText("transactions.txt", text +
                System.Environment.NewLine);
        } 
    }
   
}
   
