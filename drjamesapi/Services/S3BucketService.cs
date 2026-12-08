using Amazon.S3;
using Amazon.S3.Model;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Services.IServices;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using static drjamesapi.Helpers.ApiException;

namespace drjamesapi.Services
{
    /// <summary>
    /// Class implementing IS3BucketService interface for s3 buket management.
    /// </summary>
    public class S3BucketService : IS3BucketService
    {
        private readonly IAmazonS3 _s3Client;
        /// <summary>
        /// S3BucketService constructor used to inject other services
        /// </summary>
        /// <param name="s3Client"></param>
        public S3BucketService(IAmazonS3 s3Client)
        {
            _s3Client = s3Client;
        }

        /// <summary>
        /// This method is used to delete file from s3 bucket
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <returns>Success if deleted</returns>
        public async Task<string> DeleteFileFromS3(string fileName)
        {
            try
            {
                //return "https://cdn.sowerent.com/" + fileName;
                await _s3Client.DeleteObjectAsync("sowerent", fileName.Replace("https://cdn.sowerent.com/", ""));
                //await _s3Client.DeleteObjectAsync("sowerent", fileName.Replace("https://sowerent.s3.amazonaws.com/", ""));
                return "Success";
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        /// <summary>
        /// This method is used to upload file to s3 bucket
        /// </summary>
        /// <param name="file">IFormFile Type</param>
        /// <param name="fileName">File Name with path</param>
        /// <returns>file name with full path</returns> 
        public async Task<string> UploadFileToS3(IFormFile file, string fileName)
        {
            string contentType = file.ContentType; // file is of type IFormFile 
            const long maxFileSizeInBytes = 3 * 1024 * 1024;
            if (!contentType.Contains("png") && !contentType.Contains("jpeg") && !contentType.Contains("jpg"))
            {
                if (file.Length > maxFileSizeInBytes)
                {
                    //throw an error if the file size is more than 3 mb
                    ServerResult.ThrowServerError("File size can't be more than 3 mb");
                }
            }

            try
            { 
                Stream fileStream = file.OpenReadStream();  
                if (!contentType.Contains("png") && !contentType.Contains("jpeg") && !contentType.Contains("jpg"))
                { 

                    var requestD = new PutObjectRequest()
                    {
                        BucketName = "sowerent",
                        Key = fileName,//string.IsNullOrEmpty(prefix) ? requestDTO.ProfileImage.FileName : $"{prefix?.TrimEnd('/')}/{requestDTO.ProfileImage.FileName}",
                        InputStream = file.OpenReadStream()

                    };
                    requestD.Metadata.Add("Content-Type", file.ContentType);
                    await _s3Client.PutObjectAsync(requestD);

                    return "https://cdn.sowerent.com/" + fileName;
                    //return "https://sowerent.s3.amazonaws.com/" + fileName;
                }


                // Prepare a memory stream for the compressed image
                using var outputStream = new MemoryStream();

                // Load the image from the input stream
                using (Image img = Image.FromStream(fileStream))
                {
                    // Calculate new dimensions to maintain aspect ratio
                    int originalWidth = img.Width;
                    int originalHeight = img.Height;

                    int targetWidth = 1000;

                    if (originalWidth > targetWidth)
                    {
                        int targetHeight = (int)((double)originalHeight / originalWidth * targetWidth); 
                        // Resize the image
                        using (Bitmap resizedImg = new Bitmap(targetWidth, targetHeight))
                        {
                            using (Graphics g = Graphics.FromImage(resizedImg))
                            {
                                g.CompositingQuality = CompositingQuality.HighQuality;
                                g.SmoothingMode = SmoothingMode.HighQuality;
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.DrawImage(img, 0, 0, targetWidth, targetHeight);
                            }

                            // Get the appropriate codec
                            //string mimeType = contentType.Contains("png") ? "image/png" : "image/jpeg";
                            string mimeType = contentType.Contains("png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
                            ImageCodecInfo codec = CommonSettings.GetEncoderInfo(mimeType);
                            if (codec == null)
                                throw new InvalidOperationException($"Codec for mimeType {mimeType} not found.");

                            // Set encoder parameters (only applies to JPEG for quality adjustment)
                            //EncoderParameters encoderParams = new EncoderParameters(1);
                            //EncoderParameter qualityParam = new EncoderParameter(Encoder.Quality, 80);
                            //encoderParams.Param[0] = qualityParam;

                            EncoderParameters encoderParams = new EncoderParameters(1)
                            {
                                Param = { [0] = new EncoderParameter(Encoder.Quality, 80L) }
                            };


                            // Save the resized and compressed image to the memory stream
                            resizedImg.Save(outputStream, codec, encoderParams);
                        }
                    }
                    else
                    {
                        // Get the appropriate codec
                        string mimeType = contentType.Contains("png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
                        ImageCodecInfo codec = CommonSettings.GetEncoderInfo(mimeType);
                        if (codec == null)
                            throw new InvalidOperationException($"Codec for mimeType {mimeType} not found.");

                        //// Set encoder parameters (only applies to JPEG for quality adjustment)
                        //EncoderParameters encoderParams = new EncoderParameters(1);
                        //EncoderParameter qualityParam = new EncoderParameter(Encoder.Quality, 80);
                        //encoderParams.Param[0] = qualityParam;

                        EncoderParameters encoderParams = new EncoderParameters(1)
                        {
                            Param = { [0] = new EncoderParameter(Encoder.Quality, 80L) }
                        };

                        // Save the compressed image to the memory stream
                        img.Save(outputStream, codec, encoderParams);
                    }
                }

                var request = new PutObjectRequest()
                {
                    BucketName = "sowerent",
                    Key = fileName,//string.IsNullOrEmpty(prefix) ? requestDTO.ProfileImage.FileName : $"{prefix?.TrimEnd('/')}/{requestDTO.ProfileImage.FileName}",
                                   //InputStream = file.OpenReadStream()
                    InputStream = outputStream
                };
                request.Metadata.Add("Content-Type", file.ContentType);
                await _s3Client.PutObjectAsync(request);

                //return "https://sowerent.s3.amazonaws.com/" + fileName;
                return "https://cdn.sowerent.com/" + fileName;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        /// <summary>
        /// This method is used to upload file to s3 bucket
        /// </summary>
        /// <param name="file">IFormFile Type</param>
        /// <param name="fileName">File Name with path</param>
        /// <returns>file name with full path</returns> 
        public async Task<string> UploadBitmapFileToS3(Bitmap file, string fileName)
        {
            try
            {
                using (var ms = new MemoryStream())
                {
                    file.Save(ms, System.Drawing.Imaging.ImageFormat.Png); // Save the image to the stream
                    ms.Position = 0; // Reset the position of the stream to the beginning

                    var request = new PutObjectRequest()
                    {
                        BucketName = "sowerent",
                        Key = fileName,//string.IsNullOrEmpty(prefix) ? requestDTO.ProfileImage.FileName : $"{prefix?.TrimEnd('/')}/{requestDTO.ProfileImage.FileName}",
                        InputStream = ms
                    };

                    request.Metadata.Add("Content-Type", "image/png");
                    await _s3Client.PutObjectAsync(request);
                }

                return "https://cdn.sowerent.com/" + fileName;
                //return "https://sowerent.s3.amazonaws.com/" + fileName;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        /// <summary>
        /// This method is used to upload pdf file (memory stream) to s3 bucket
        /// </summary>
        /// <param name="file">MemoryStream Type</param>
        /// <param name="fileName">File Name with path</param>
        /// <returns>file name with full path</returns> 
        public async Task<string> UploadPDFFileStreamToS3(MemoryStream file, string fileName)
        {
            try
            {

                var request = new PutObjectRequest()
                {
                    BucketName = "sowerent",
                    Key = fileName,//string.IsNullOrEmpty(prefix) ? requestDTO.ProfileImage.FileName : $"{prefix?.TrimEnd('/')}/{requestDTO.ProfileImage.FileName}",
                    InputStream = file
                };

                request.Metadata.Add("Content-Type", "application/pdf");
                await _s3Client.PutObjectAsync(request);

                return "https://cdn.sowerent.com/" + fileName;

                //return "https://sowerent.s3.amazonaws.com/" + fileName;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

    }
}
