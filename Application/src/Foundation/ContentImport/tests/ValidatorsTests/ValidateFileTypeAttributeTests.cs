using BG.Foundation.ContentImport.Validators;
using NSubstitute;
using System.Web;
using Xunit;

namespace BG.Foundation.ContentImport.Tests.ValidatorsTests
{
    public class ValidateFileTypeAttributeTests
    {
        private readonly string _excelFileName = "import-file.xlsx";
        private readonly string _csvFileName = "import-file.xlsx.csv";
        private readonly string _supportedFileExtensions = "xlt,xls,xlsx";
        private readonly string _fileNameWithoutExtension = "file";

        [Fact]
        public void ValidateFileTypeAttribute_IsExcelFile()
        {
            var file = Substitute.For<HttpPostedFileBase>();
            file.FileName.Returns(_excelFileName);

            var fileValidator = new ValidateFileTypeAttribute(_supportedFileExtensions);
            var isValid = fileValidator.IsValid(file);

            Assert.True(isValid);
        }

        [Fact]
        public void ValidateFileTypeAttribute_NotValid()
        {
            var file = Substitute.For<HttpPostedFileBase>();
            file.FileName.Returns(_csvFileName);

            var fileValidator = new ValidateFileTypeAttribute(_supportedFileExtensions);
            var isValid = fileValidator.IsValid(file);

            Assert.False(isValid);
        }

        [Fact]
        public void ValidateFileTypeAttribute_UnableToGetFileExtension()
        {
            var file = Substitute.For<HttpPostedFileBase>();
            file.FileName.Returns(_fileNameWithoutExtension);

            var fileValidator = new ValidateFileTypeAttribute(_supportedFileExtensions);
            var isValid = fileValidator.IsValid(file);

            Assert.False(isValid);
        }
    }
}
