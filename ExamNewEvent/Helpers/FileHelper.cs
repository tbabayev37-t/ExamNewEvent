namespace ExamNewEvent.Helpers
{
    public static class FileHelper
    {
        public static bool CheckSize(this IFormFile file, int mb)
        {
            return file.Length < mb * 1024 * 1024;
        }
        public static bool CheckType(this IFormFile file, string type)
        {
            return file.ContentType.Contains("image");
        }
        public static async Task<string> UploadFile(this IFormFile file, string folderPath)
        {
            string UniqueFileName = Guid.NewGuid().ToString() + file.FileName;
            string path = Path.Combine(folderPath, UniqueFileName);
            using FileStream stream = new(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return UniqueFileName;
        }
        public static void DeleteFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
