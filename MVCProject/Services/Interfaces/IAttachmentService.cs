using System.Net.Mime;

namespace MVCProject.Services.Interfaces
{
    public interface IAttachmentService
    {
        //Uploads
        Task<string> UploadFileAsync(Stream fileStream, string fileName,String folderName, CancellationToken ct=default);
        //Delete
        bool Delete(string fileName, string folderName);
        //GetFile
        (Stream stream , ContentType contenttype)? GetFile(string fileName, string folderName);

    }
}
