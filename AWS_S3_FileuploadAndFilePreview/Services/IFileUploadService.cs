using Amazon.S3.Model;

namespace AWS_S3_FileuploadAndFilePreview.Services
{
    public interface IFileUploadService
    {
        //"formFile" name should be same as in the " <input type="file" name="formFile" multiple />"
        public ValueTask<PutObjectResponse> UploadFileAsync(Guid id,IFormFile formFile);
        public ValueTask<GetObjectResponse> GetFileAsync(Guid id);
        public ValueTask<ListObjectsResponse> GetFileListAsync();



    }
}
