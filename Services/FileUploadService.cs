namespace BookstoreCatalog.Mvc.Services;

public interface IFileUploadService
{
    Task<string> SaveBookImageAsync(IFormFile file);
    void DeleteBookImage(string? imageUrl);
}

public class FileUploadService : IFileUploadService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FileUploadService> _logger;

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSizeBytes = 2 * 1024 * 1024;

    public FileUploadService(IWebHostEnvironment environment, ILogger<FileUploadService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string> SaveBookImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new InvalidOperationException("Vui lòng chọn file ảnh.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException($"Định dạng file không được phép. Chỉ chấp nhận: {string.Join(", ", AllowedExtensions)}");

        if (file.Length > MaxFileSizeBytes)
            throw new InvalidOperationException("File vượt quá giới hạn 2MB.");

        var safeName = $"{Guid.NewGuid():N}{ext}";
        var folder = Path.Combine(_environment.WebRootPath, "uploads", "books");
        Directory.CreateDirectory(folder);
        var fullPath = Path.Combine(folder, safeName);

        using (var stream = new FileStream(fullPath, FileMode.CreateNew))
        {
            await file.CopyToAsync(stream);
        }

        _logger.LogInformation("Book image saved. SafeName={SafeName}, OriginalName={OriginalName}, Size={Size}",
            safeName, file.FileName, file.Length);

        return $"/uploads/books/{safeName}";
    }

    public void DeleteBookImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return;

        var fileName = Path.GetFileName(imageUrl);
        var fullPath = Path.Combine(_environment.WebRootPath, "uploads", "books", fileName);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("Old book image deleted. FileName={FileName}", fileName);
        }
    }
}
