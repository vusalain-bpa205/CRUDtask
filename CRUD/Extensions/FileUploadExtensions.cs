namespace CRUD.Extensions
{
    public static class FileUploadExtensions
    {
        public static string SaveImage(this IFormFile formFile, IWebHostEnvironment environment, string folder)  
        {
            string path = Path.Combine(environment.WebRootPath, folder);
            string fileName = formFile.FileName;
            string fullPath = Path.Combine(path, fileName);
            //C:\Users\ll novbe\OneDrive\Desktop\CRUD\wwwroot\uploads\slider\narmin.jpg
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                formFile.CopyTo(stream);
            }
            return fileName;
        }
    }
}