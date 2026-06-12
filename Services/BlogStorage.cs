using Azure.Storage.Blobs;
namespace EventEaseSystem.Services
{
    public class BlogStorage
    {
        //Stored the Azure Storage connection string in app settings for security and flexibility
        private readonly string _connectionString;

        //Name of the container in Azure Blob Storage where images will be stored
        private readonly string _containerName = "eventsease-images";

        public BlogStorage(IConfiguration config)
        {
            _connectionString = config["AzureBlobStorage:ConnectionString"];
        }


        // Uploads a file (image) to Azure Blob Storage and returns the URL of the uploaded image
     
        public async Task<string> UploadFileAsync(IFormFile file)
        {
            // create a connection to the blob container
            var blobContainerClient = new BlobContainerClient(_connectionString, _containerName);

          
            await blobContainerClient.CreateIfNotExistsAsync();

            //Generate a unique name for the blob to avoid conflicts
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            //Get a reference to the blob (file) we want to upload
            var blobClient = blobContainerClient.GetBlobClient(fileName);

            //get the file stream and upload it to Azure Blob Storage
            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }
            //return the URL of the uploaded image 
            return blobClient.Uri.ToString();
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return;

            var fileName = Path.GetFileName(new Uri(fileUrl).LocalPath);

            var blobContainerClient = new BlobContainerClient(_connectionString, _containerName);
            var blobClient = blobContainerClient.GetBlobClient(fileName);

            await blobClient.DeleteIfExistsAsync();
        }
    }
}
