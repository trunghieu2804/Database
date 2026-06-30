using System;
namespace FactoryDesignPattern
{
    //Define the Product Interface
    public interface IStorageProvider
    {
        void SaveFile(string fileName, byte[] fileData);
        byte[] RetrieveFile(string fileName);
    }

    //Concrete Implementations for the Products
    public class AmazonS3Provider : IStorageProvider
    {
        public void SaveFile(string fileName, byte[] fileData)
        {
            Console.WriteLine($"Saving {fileName} to Amazon S3...");
            // Logic for saving file to Amazon S3
        }

        public byte[] RetrieveFile(string fileName)
        {
            Console.WriteLine($"Retrieving {fileName} from Amazon S3...");
            // Logic for retrieving file from Amazon S3
            return new byte[0];  // Sample return
        }
    }

    public class AzureBlobProvider : IStorageProvider
    {
        public void SaveFile(string fileName, byte[] fileData)
        {
            Console.WriteLine($"Saving {fileName} to Azure Blob Storage...");
            // Logic for saving file to Azure Blob Storage
        }

        public byte[] RetrieveFile(string fileName)
        {
            Console.WriteLine($"Retrieving {fileName} from Azure Blob Storage...");
            // Logic for retrieving file from Azure Blob Storage
            return new byte[0];  // Sample return
        }
    }

    public class GoogleCloudStorageProvider : IStorageProvider
    {
        public void SaveFile(string fileName, byte[] fileData)
        {
            Console.WriteLine($"Saving {fileName} to Google Cloud Storage...");
            // Logic for saving file to Google Cloud Storage
        }

        public byte[] RetrieveFile(string fileName)
        {
            Console.WriteLine($"Retrieving {fileName} from Google Cloud Storage...");
            // Logic for retrieving file from Google Cloud Storage
            return new byte[0];  // Sample return
        }
    }

    //Factory Class to Produce the Products
    public static class StorageProviderFactory
    {
        public static IStorageProvider CreateStorageProvider(string providerName)
        {
            switch (providerName.ToLower())
            {
                case "amazons3":
                    return new AmazonS3Provider();
                case "azureblob":
                    return new AzureBlobProvider();
                case "googlecloud":
                    return new GoogleCloudStorageProvider();
                default:
                    throw new ArgumentException("Invalid storage provider name");
            }
        }
    }
    
    // Testing the Factory Design Pattern
    public class Program1
    {
        public static void Main1()
        {
            Console.WriteLine("Select your storage provider (AmazonS3, AzureBlob, GoogleCloud): ");
            string providerName = Console.ReadLine();

            try
            {
                IStorageProvider storageProvider = StorageProviderFactory.CreateStorageProvider(providerName);
                storageProvider.SaveFile("sample.txt", new byte[] { 0x01, 0x02 });   // Example of using the storage provider
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}