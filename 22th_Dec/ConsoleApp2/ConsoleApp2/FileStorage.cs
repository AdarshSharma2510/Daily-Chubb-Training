namespace ConsoleApp2
{
    interface IFileStorage
    {
        void Save(string fileName);
        void Delete(string fileName);
    }
}

namespace ConsoleApp2
{
    class LocalFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine($"{fileName} saved to Local Storage.");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine($"{fileName} deleted from Local Storage.");
        }
    }
}

namespace ConsoleApp2
{
    class AzureFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine($"{fileName} saved to Azure Storage.");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine($"{fileName} deleted from Azure Storage.");
        }
    }
}

namespace ConsoleApp2
{
    class AwsFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine($"{fileName} saved to AWS Storage.");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine($"{fileName} deleted from AWS Storage.");
        }
    }
}

namespace ConsoleApp2
{
    class FileManager
    {
        // Upload single file
        public void Upload(IFileStorage storage, string fileName)
        {
            storage.Save(fileName);
        }

        // Upload multiple files
        public void Upload(IFileStorage storage, string[] fileNames)
        {
            foreach (string file in fileNames)
            {
                storage.Save(file);
            }
        }
    }
}