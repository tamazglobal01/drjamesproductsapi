using System.Drawing;

namespace drjamesapi.Services.IServices
{
    /// <summary>
    /// Interface defining operations for S3 Bucket functionality.
    /// </summary>
    public interface IS3BucketService
    {
        /// <summary>
        /// This method is used to upload file to s3 bucket
        /// </summary>
        /// <param name="file">IFormFile Type</param>
        /// <param name="fileName">File Name with path</param>
        /// <returns>file name with full path</returns>
        Task<string> UploadFileToS3(IFormFile file, string fileName);

        /// <summary>
        /// Uploads a Bitmap file to an S3 bucket.
        /// </summary>
        /// <param name="file">The Bitmap object representing the image to be uploaded.</param>
        /// <param name="fileName">The name of the file to be uploaded to S3, including the desired file extension (e.g., "image.png").</param>
        /// <returns>A task representing the asynchronous operation. The task result contains the URL of the uploaded file in S3 if successful, or an empty string if an error occurs.</returns>
        Task<string> UploadBitmapFileToS3(Bitmap file, string fileName);

        /// <summary>
        /// This method is used to delete file from s3 bucket
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <returns>Success if deleted</returns>
        Task<string> DeleteFileFromS3(string fileName);
        /// <summary>
        /// This method is used to upload pdf file (memory stream) to s3 bucket
        /// </summary>
        /// <param name="file">MemoryStream Type</param>
        /// <param name="fileName">File Name with path</param>
        /// <returns>file name with full path</returns> 
        Task<string> UploadPDFFileStreamToS3(MemoryStream file, string fileName); 



    }
}
