using DocumentGenerator1.Models;

namespace DocumentGenerator1.Services
{
    public interface IPdfService
    {
        Task<byte[]> GenerateDocumentFromTemplateAsync(Template template, Dictionary<string, string> formData, ApplicationUser user);
        Task<byte[]> GenerateInvoiceAsync(decimal amount, string userId, string documentId);
        Task<byte[]> GenerateReportAsync(string title, List<string> headers, List<Dictionary<string, string>> data);
        string SavePdfFile(byte[] pdfContent, string fileName);
    }
}
