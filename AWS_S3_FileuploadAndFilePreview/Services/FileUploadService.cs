using Amazon.S3;
using Amazon.S3.Model;

namespace AWS_S3_FileuploadAndFilePreview.Services
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IAmazonS3 _amazons3;
        private readonly string _bucketName = "aws-scond-bucketgayansl"; // Replace with your actual bucket name
        public FileUploadService(IAmazonS3 amazons3)
        {
            _amazons3 = amazons3;
        }

        public async ValueTask<GetObjectResponse> GetFileAsync(Guid id)
        {
            var objRequest = new GetObjectRequest()
            {
                BucketName = _bucketName,
                Key = $"images/{id}"
            };
            return await _amazons3.GetObjectAsync(objRequest);
          
        }

        public async ValueTask<PutObjectResponse> UploadFileAsync(Guid id, IFormFile formFile)
        {
            var putRequest = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key =$"images/{id}",
                InputStream = formFile.OpenReadStream(),
                ContentType = formFile.ContentType,
                // Adding custom metadata
                Metadata = { 
                    ["x-amz-meta-title"] = formFile.FileName, 
                    ["x-amz-meta-date"] = DateTime.UtcNow.ToString()  
                }


            };
            return await  _amazons3.PutObjectAsync(putRequest);


        }

        public async ValueTask<ListObjectsResponse> GetFileListAsync()
        {
            var listobjreq = new ListObjectsRequest()
            {
                BucketName = this._bucketName
            };

            return await _amazons3.ListObjectsAsync(listobjreq);

        }
    }
}
