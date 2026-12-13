namespace GymManagementSystemOnline.Services.Contract
{
    public interface IAttachementService
    {
        //Upload
        Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
        //Delete

        //Get File
    }
}
