using drjamesapi.Models.DTO;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Serilog;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace drjamesapi.Helpers
{
    public class CommonSettings
    {
        /// <summary>
        /// Ip Address of user 
        /// </summary>
        /// <param name="_accessor"></param>
        /// <returns></returns>
        public static string IPAddress(IActionContextAccessor _accessor)
        {
            string ipadd = "";
            try
            {
                String ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
                //HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                //if (string.IsNullOrEmpty(ip))
                //{
                //    ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                //}
                ipadd = ip;
            }
            catch (Exception ex)
            {

            }
            return ipadd;
        }

        /// <summary>
        /// This method is for Encription  
        /// </summary>
        /// <param name="clearText"></param>
        /// <returns></returns>
        public static string Encrypt(string clearText)
        {
            string EncryptionKey = "ANV098989895550$%^&*MYQ";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }
        /// <summary>
        /// This method is for Decrypting the what data we sent
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public static string Decrypt(string cipherText)
        {
            string EncryptionKey = "ANV098989895550$%^&*MYQ";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

        public static string GetUrl(IActionContextAccessor _accessor)
        {
            string url = _accessor.ActionContext.HttpContext.Request.Host.ToString() + _accessor.ActionContext.HttpContext.Request.Path.ToString() + _accessor.ActionContext.HttpContext.Request.QueryString.ToString();
            return url;
        }
        public static void SaveJpeg(string path, System.Drawing.Image img, int quality)
        {
            if (quality < 0 || quality > 100)
                throw new ArgumentOutOfRangeException("quality must be between 0 and 100.");

            // Encoder parameter for image quality 
            EncoderParameter qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
            // JPEG image codec 
            ImageCodecInfo jpegCodec = GetEncoderInfo("image/jpeg");
            EncoderParameters encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = qualityParam;

            //img.Width = 800;
            img.Save(path, jpegCodec, encoderParams);
        }

        public static void SavePng(string path, System.Drawing.Image img, int quality)
        {
            if (quality < 0 || quality > 100)
                throw new ArgumentOutOfRangeException("quality must be between 0 and 100.");

            // Encoder parameter for image quality 
            EncoderParameter qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
            // PNG image codec 
            ImageCodecInfo jpegCodec = GetEncoderInfo("image/png");
            EncoderParameters encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = qualityParam;

            //img.Width = 800;
            img.Save(path, jpegCodec, encoderParams);
        }

        public static System.Drawing.Image ScaleImageBig(System.Drawing.Image image, int height, int width)
        {
            var newImage = new Bitmap(width, height);
            using (var g = Graphics.FromImage(newImage))
            {
                g.DrawImage(image, 0, 0, width, height);
            }
            return newImage;
        }

        public static ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            // Get image codecs for all image formats 
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();

            // Find the correct image codec 
            for (int i = 0; i < codecs.Length; i++)
                if (codecs[i].MimeType == mimeType)
                    return codecs[i];

            return null;
        }

        public static System.Drawing.Image ScaleImageSmall(System.Drawing.Image image, int height, int width)
        {
            var newWidth = width;
            var newHeight = height;
            var newImage = new Bitmap(newWidth, newHeight);
            using (var g = Graphics.FromImage(newImage))
            {
                g.DrawImage(image, 0, 0, newWidth, newHeight);
            }
            return newImage;
        }

        public static System.Drawing.Image ScaleImage(System.Drawing.Image image, int height, int width)
        {
            var newImage = new Bitmap(width, height);
            using (var g = Graphics.FromImage(newImage))
            {
                g.DrawImage(image, 0, 0, width, height);
            }
            return newImage;
        }

        public static string UploadImagesWithCompression(IFormFile imgg_, int hei_, int wid_, string folderPath)
        {
            string img = "";
            if (imgg_ != null)
            {

                Random rnd = new Random();
                string random = rnd.Next(100000, 999999).ToString();
                var ext = Path.GetExtension(imgg_.FileName);
                string uniqueFileName = Directory.GetCurrentDirectory() + "/wwwroot/" + folderPath + "/" + random + "_" + Path.GetFileNameWithoutExtension(imgg_.FileName).Replace(" ", "-").Replace(".", "") + ext;

                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                {
                    using (var ms = new MemoryStream())
                    {
                        imgg_.CopyTo(ms);
                        var fileBytes = ms.ToArray();
                        var bmp = new Bitmap(ms);
                        System.Drawing.Image objImagesmallBig = CommonSettings.ScaleImageBig(bmp, bmp.Height, bmp.Width);
                        if (bmp.Height != hei_ && bmp.Width != wid_)
                        {
                            return "dimension";
                        }
                        if (ext == ".png")
                        {
                            SavePng(uniqueFileName, objImagesmallBig, 80);
                        }
                        else
                        {
                            SaveJpeg(uniqueFileName, objImagesmallBig, 80);
                        }
                    }
                }
                else if (ext == ".webp")
                {
                    using (var stream = new FileStream(uniqueFileName, FileMode.Create))
                    {
                        imgg_.CopyTo(stream);
                    }
                }
                else
                {
                    return "extension";
                }
                img = folderPath + "/" + random + "_" + Path.GetFileNameWithoutExtension(imgg_.FileName).Replace(" ", "-").Replace(".", "") + ext;
            }
            return img;
        }
        public static string UploadImagesWithCompression(IFormFile imgg_)
        {
            string img = "";
            if (imgg_ != null)
            {

                Random rnd = new Random();
                string random = rnd.Next(100000, 999999).ToString();
                var ext = Path.GetExtension(imgg_.FileName);
                string uniqueFileName = Directory.GetCurrentDirectory() + "/wwwroot/ImgUpload/" + random + "_" + Path.GetFileNameWithoutExtension(imgg_.FileName).Replace(" ", "-").Replace(".", "") + ext;

                if (ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                {
                    using (var ms = new MemoryStream())
                    {
                        imgg_.CopyTo(ms);
                        var fileBytes = ms.ToArray();
                        var bmp = new Bitmap(ms);
                        System.Drawing.Image objImagesmallBig = CommonSettings.ScaleImageBig(bmp, bmp.Height, bmp.Width);
                        SaveJpeg(uniqueFileName, objImagesmallBig, 80);
                    }
                }
                else if (ext == ".png")
                {
                    using (var ms = new MemoryStream())
                    {
                        imgg_.CopyTo(ms);
                        var fileBytes = ms.ToArray();
                        var bmp = new Bitmap(ms);
                        System.Drawing.Image objImagesmallBig = CommonSettings.ScaleImageBig(bmp, bmp.Height, bmp.Width);
                        SavePng(uniqueFileName, objImagesmallBig, 80);
                    }
                }
                else if (ext == ".webp")
                {
                    using (var stream = new FileStream(uniqueFileName, FileMode.Create))
                    {
                        imgg_.CopyTo(stream);
                    }
                }
                else
                {
                    return "extension";
                }
                img = "ImgUpload/" + random + "_" + Path.GetFileNameWithoutExtension(imgg_.FileName).Replace(" ", "-").Replace(".", "") + ext;
            }
            return img;
        }
        public static string UploadImagesWithoutCompression(IFormFile imgg_)
        {
            string img = "";
            if (imgg_ != null)
            {
                CommonSettings settings = new CommonSettings();
                Random rnd = new Random();
                string random = rnd.Next(100000, 999999).ToString();
                var ext = Path.GetExtension(imgg_.FileName);
                if (ext != ".png" && ext == ".jpg" && ext == ".jpeg" && ext == ".gif" && ext == ".webp")
                {
                    return "extension";
                }
                string uniqueFileName = Directory.GetCurrentDirectory() + "/wwwroot/DocUpload/" + random + "_" + Path.GetFileNameWithoutExtension(imgg_.FileName).Replace(" ", "-").Replace(".", "") + ext;
                using (var stream = new FileStream(uniqueFileName, FileMode.Create))
                {
                    imgg_.CopyTo(stream);
                }
                img = "DocUpload/" + random + "_" + Path.GetFileNameWithoutExtension(imgg_.FileName).Replace(" ", "-").Replace(".", "") + ext;
            }
            return img;
        }
        public static string UploadAnyFiles(IFormFile fls_)
        {
            string img = "";
            if (fls_ != null)
            {
                CommonSettings settings = new CommonSettings();
                Random rnd = new Random();
                string random = rnd.Next(100000, 999999).ToString();
                var ext = Path.GetExtension(fls_.FileName);
                string uniqueFileName = Directory.GetCurrentDirectory() + "/wwwroot/DocUpload/" + random + "_" + Path.GetFileNameWithoutExtension(fls_.FileName).Replace(" ", "-").Replace(".", "") + ext;
                
                using (var stream = new FileStream(uniqueFileName, FileMode.Create))
                {
                    fls_.CopyTo(stream);
                }
                img = "DocUpload/" + random + "_" + Path.GetFileNameWithoutExtension(fls_.FileName).Replace(" ", "-").Replace(".", "") + ext;
            }
            return img;
        }
        public static string UploadPDFFiles(IFormFile fls_)
        {
            string img = "";
            if (fls_ != null)
            {
                CommonSettings settings = new CommonSettings();
                Random rnd = new Random();
                string random = rnd.Next(100000, 999999).ToString();
                var ext = Path.GetExtension(fls_.FileName);
                if (ext != ".pdf")
                {
                    return "extension";
                }
                string uniqueFileName = Directory.GetCurrentDirectory() + "/wwwroot/DocUpload/" + random + "_" + Path.GetFileNameWithoutExtension(fls_.FileName).Replace(" ", "-").Replace(".", "") + ext;
                using (var stream = new FileStream(uniqueFileName, FileMode.Create))
                {
                    fls_.CopyTo(stream);
                }
                img = "DocUpload/" + random + "_" + Path.GetFileNameWithoutExtension(fls_.FileName).Replace(" ", "-").Replace(".", "") + ext;
            }
            return img;
        }

        public static string ImageResolutionValidationAspectRation(IFormFile file)
        {
            string res = "";
            try
            {
                Image myImage = Image.FromStream(file.OpenReadStream());
                int x = myImage.Width;
                int y = myImage.Height;
                string aspectRatio = string.Format("{0}:{1}", x / GCD(x, y), y / GCD(x, y));

                if (aspectRatio == "71∶55")
                {
                    res = "Invalid image resolution(Image resolution should be 71∶55 aspect ratio).";
                }
            }
            catch (Exception ex) { }
            return res;
        }

        public static Bitmap ByteArrayToBitmap(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                Bitmap bitmap = new Bitmap(ms);
                return bitmap;
            }
        }

        static int GCD(int a, int b)
        {
            int Remainder;

            while (b != 0)
            {
                Remainder = a % b;
                a = b;
                b = Remainder;
            }

            return a;
        }


        public static string ConvertNumbertoWords(int num)
        {
            //if (number == 0)
            //    return "ZERO";
            //if (number < 0)
            //    return "minus " + ConvertNumbertoWords(Math.Abs(number));
            //string words = "";
            //if ((number / 1000000) > 0)
            //{
            //    words += ConvertNumbertoWords(number / 1000000) + " MILLION ";
            //    number %= 1000000;
            //}
            //if ((number / 1000) > 0)
            //{
            //    words += ConvertNumbertoWords(number / 1000) + " THOUSAND ";
            //    number %= 1000;
            //}
            //if ((number / 100) > 0)
            //{
            //    words += ConvertNumbertoWords(number / 100) + " HUNDRED ";
            //    number %= 100;
            //}
            //if (number > 0)
            //{
            //    if (words != "")
            //        words += " ";
            //    var unitsMap = new[] { "ZERO", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN" };
            //    var tensMap = new[] { "ZERO", "TEN", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY" };

            //    if (number < 20)
            //        words += unitsMap[number];
            //    else
            //    {
            //        words += tensMap[number / 10];
            //        if ((number % 10) > 0)
            //            words += " " + unitsMap[number % 10];
            //    }
            //}
            //return words;

            if (num == 0)
                return "Zero";

            if (num < 0)
                return "Not supported";

            var words = "";
            string[] strones = { "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
            string[] strtens = { "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };


            int crore = 0, lakhs = 0, thousands = 0, hundreds = 0, tens = 0, single = 0;


            crore = num / 10000000; num = num - crore * 10000000;
            lakhs = num / 100000; num = num - lakhs * 100000;
            thousands = num / 1000; num = num - thousands * 1000;
            hundreds = num / 100; num = num - hundreds * 100;
            if (num > 19)
            {
                tens = num / 10; num = num - tens * 10;
            }
            single = num;


            if (crore > 0)
            {
                if (crore > 19)
                    words += ConvertNumbertoWords(crore) + "Crore ";
                else
                    words += strones[crore - 1] + " Crore ";
            }

            if (lakhs > 0)
            {
                if (lakhs > 19)
                    words += ConvertNumbertoWords(lakhs) + "Lakh ";
                else
                    words += strones[lakhs - 1] + " Lakh ";
            }

            if (thousands > 0)
            {
                if (thousands > 19)
                    words += ConvertNumbertoWords(thousands) + "Thousand ";
                else
                    words += strones[thousands - 1] + " Thousand ";
            }

            if (hundreds > 0)
                words += strones[hundreds - 1] + " Hundred ";

            if (tens > 0)
                words += strtens[tens - 2] + " ";

            if (single > 0)
                words += strones[single - 1] + " ";

            return words;


        }


        public static string ConvertFileToBase64(string fileUrl)
        {
            using (WebClient client = new WebClient())
            {
                // Download the file data as a byte array
                byte[] fileData = client.DownloadData(fileUrl);

                // Convert the byte array to a Base64 string
                string base64String = Convert.ToBase64String(fileData);

                return base64String;
            }
        }


        public static APIResponse<T> HandleException<T>(Exception ex)
        {

            if (ex is HttpRequestException httpEx && httpEx.StatusCode.HasValue)
            {
                return new APIResponse<T>
                {
                    StatusCode = (int)httpEx.StatusCode.Value,
                    StatusMessage = ex.Message,
                    Data = default(T)
                };
            }
            else
            {
                return new APIResponse<T>
                {
                    StatusCode = 500,
                    StatusMessage = ex.Message + "test",
                    Data = default(T),
                };
            }
        }

        public static string MaskMobileNumber(string mobileNumber)
        {
            if (string.IsNullOrWhiteSpace(mobileNumber) || mobileNumber.Length < 4)
                return mobileNumber;

            // Show first 2 and last 2 digits, mask the rest
            string firstTwo = mobileNumber.Substring(0, 2);
            string lastTwo = mobileNumber.Substring(mobileNumber.Length - 2, 2);
            string maskedMiddle = new string('*', mobileNumber.Length - 4);

            return firstTwo + maskedMiddle + lastTwo;
        }

        public static string MaskEmailAddress(string emailAddress)
        {
            if (string.IsNullOrWhiteSpace(emailAddress) || emailAddress.Length < 6)
                return emailAddress;

            // Show first 2 and last 2 digits, mask the rest
            string firstTwo = emailAddress.Substring(0, 3);
            string lastTwo = emailAddress.Substring(emailAddress.Length - 3, 3);
            string maskedMiddle = new string('*', emailAddress.Length - 6);

            return firstTwo + maskedMiddle + lastTwo;
        }
        public  static  void EnsureDirectoryExists(string path)
        {
            if (!System.IO.Directory.Exists(path))
            {
                try
                {
                    System.IO.Directory.CreateDirectory(path);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Exception occurred in {nameof(CommonSettings)}");
                }
            }
        }

    }
}
