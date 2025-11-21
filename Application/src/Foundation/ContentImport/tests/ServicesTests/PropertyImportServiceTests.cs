using BG.Foundation.ContentImport.Enums;
using BG.Foundation.ContentImport.Models;
using BG.Foundation.ContentImport.Services;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Foundation.ContentImport.Tests.ServicesTests
{
    public class PropertyImportServiceTests : IDisposable
    {
        private readonly string _defaultRootPath = "/sitecore/content";
        private readonly string _sourceFieldBodyBulletPoints = "Property Bullet Points";
        private readonly string _sourceFieldBodyText = "Property Body Text";
        private readonly string _sourceFieldBrochureNumber = "1";
        private readonly string _sourceFieldDevelopmentArticleId = "AAf6be5e-bcf4-e911-a813-000d3a7ed330";
        private readonly string _sourceFieldPlotCode = "P00060";
        private readonly string _sourceFieldSiteCode = "O461";
        private readonly string _sourceFieldBrochureArticleIds = "{44334A5A-2674-429E-98C1-EE620B7C60C8}";
        private readonly string _sourceFieldHeaderPdfItem = "{44334A5A-2674-429E-98C1-EE620B7C60C7}";
        private readonly string _sourceFieldHeaderMediaItem = "{44334A5A-2674-429E-98C1-EE620B7C60C9}";
        private readonly string _imageTemplateId = "{F1828A2C-7E5D-4BBD-98CA-320474871548}";
        private readonly string _imageMimeTypeFieldId = "{6F47A0A5-9C94-4B48-ABEB-42D38DEF6054}";
        private readonly string _pngMimeType = "image/png";
        private readonly string _pdfMimeType = "application/pdf";
        private readonly ID _dynamicDevelopment1Id = ID.NewID;
        private readonly ID _mhpDevelopmentId = ID.NewID;
        private readonly ID _mhpPropertyDataFolder = ID.NewID;
        private readonly ID _mhpPropertyPageId = ID.NewID;
        private readonly ID _mhpPropsFolder = ID.NewID;
        private readonly Db _db;
        private readonly IPropertyImportService _propertyImportService;
        private readonly PropertyItem _propertyItem;

        public PropertyImportServiceTests()
        {
            _db = new Db();
            _propertyImportService = new PropertyImportService();
            _propertyItem = GeneratePropertyItem();
            InitializeRequiredItems(_db);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void ImportItem_CreateItem_Valid()
        {
            _db.Add(new DbTemplate("Property Page", Templates.PropertyPage.Id));
            var parentItem = new DbItem("Developments");
            _propertyItem.ParentId = parentItem.ID;
            _db.Add(parentItem);
            _propertyImportService.ImportItem(_propertyItem);
            var item = Sitecore.Context.Database.GetItem(_propertyItem.Id);

            Assert.NotNull(item);
        }

        [Fact]
        public void ImportItem_CreateItems_Valid()
        {
            _db.Add(new DbTemplate("Property Page", Templates.PropertyPage.Id) { new DbField("Image") });
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            Assert.True(importStatus.Status == Status.Success);

            foreach (var propertyStatus in importStatus.PropertyImportStatuses)
            {
                Assert.Equal(ImportStatus.Created, propertyStatus.Status);
            }
        }

        [Fact]
        public void ImportItem_CreateItems_NotValid()
        {
            _db.Add(new DbTemplate("Property Page", Templates.PropertyPage.Id));
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            foreach (var propertyStatus in importStatus.PropertyImportStatuses)
            {
                Assert.Equal(ImportStatus.UnableToImport, propertyStatus.Status);
            }
        }

        [Fact]
        public void ImportItems_DevelopmentArticleId_IsNull()
        {
            _propertyItem.SourceFieldDevelopmentArticleId = string.Empty;
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            foreach (var propertyStatus in importStatus.PropertyImportStatuses)
            {
                Assert.Equal(ImportStatus.NotValid, propertyStatus.Status);
            }
        }

        [Fact]
        public void ImportItems_DynamicDev_IsNull()
        {
            _db.GetItem(_dynamicDevelopment1Id).Delete();
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            foreach (var propertyStatus in importStatus.PropertyImportStatuses)
            {
                Assert.Equal(ImportStatus.NotValid, propertyStatus.Status);
            }
        }

        [Fact]
        public void ImportItems_MhpDev_IsNull()
        {
            _db.Add(new DbTemplate("Property Page", Templates.PropertyPage.Id));
            var mhpItem = _db.GetItem(Constants.Settings.PropertyImportSettings.MHPDevelopmentsRootPath);
            mhpItem.DeleteChildren();
            var propertyImportService = new PropertyImportService();
            var importStatus = propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            foreach (var propertyStatus in importStatus.PropertyImportStatuses)
            {
                Assert.Equal(ImportStatus.NotValid, propertyStatus.Status);
            }
        }

        [Fact]
        public void ImportItems_PropertyDataFolder_IsNull()
        {
            var propertyDataFolder = _db.GetItem(_mhpPropertyDataFolder);
            propertyDataFolder.Delete();
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            importStatus.PropertyImportStatuses.ForEach(x => Assert.Equal(ImportStatus.NotValid, x.Status));
        }

        [Fact]
        public void ImportItems_EmptyBrochureArticle()
        {
            _propertyItem.SourceFieldBrochureArticles = $"| |{_sourceFieldBrochureArticleIds}";
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            importStatus.PropertyImportStatuses.ForEach(x => Assert.Equal(ImportStatus.NotValid, x.Status));
        }

        [Fact]
        public void ImportItems_SourceMediaItem_IsNull()
        {
            _propertyItem.SourceFieldHeaderMediaItem = string.Empty;
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            Assert.Null(_propertyItem.TargetFieldHeaderMediaItemId);
            importStatus.PropertyImportStatuses.ForEach(x => Assert.Equal(ImportStatus.NotValid, x.Status));
        }

        [Fact]
        public void ImportItems_SitecorMediaItem_IsNull()
        {
            _propertyItem.SourceFieldHeaderMediaItem = ID.NewID.ToString();
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            Assert.Null(_propertyItem.TargetFieldHeaderMediaItemId);
            importStatus.PropertyImportStatuses.ForEach(x => Assert.Equal(ImportStatus.NotValid, x.Status));
        }

        [Fact]
        public void ImportItems_SitecoreMediaItem_IsNotAnImage()
        {
            _db.Add(new DbItem("Pdf 1", new ID(_sourceFieldHeaderPdfItem), new ID(_imageTemplateId)) { { new ID(_imageMimeTypeFieldId), _pdfMimeType } });
            _propertyItem.SourceFieldHeaderMediaItem = _sourceFieldHeaderPdfItem;

            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            Assert.Null(_propertyItem.TargetFieldHeaderMediaItemId);
            importStatus.PropertyImportStatuses.ForEach(x => Assert.Equal(ImportStatus.NotValid, x.Status));
        }

        [Fact]
        public void ImportItems_PropertyPage_Exist()
        {
            _db.Add(new DbTemplate("Property Page", Templates.PropertyPage.Id) { new DbField("Image") });
            var propsFolder = _db.GetItem(_mhpPropsFolder);
            var sitecorePropItem = new DbItem(_propertyItem.ItemName, _mhpPropertyPageId, Templates.PropertyPage.Id);
            sitecorePropItem.ParentID = propsFolder.ID;
            _db.Add(sitecorePropItem);
            var importStatus = _propertyImportService.ImportItems(new List<PropertyItem>() { _propertyItem });

            importStatus.PropertyImportStatuses.ForEach(x => Assert.Equal(ImportStatus.Updated, x.Status));
        }

        private void InitializeRequiredItems(Db db)
        {
            db.Add(new DbTemplate("Image", new ID(_imageTemplateId)){new DbField("Mime Type", new ID(_imageMimeTypeFieldId)) });
            db.Add(new DbItem("Brochure 1", new ID(_sourceFieldBrochureArticleIds)));
            db.Add(new DbItem("Media 1", new ID(_sourceFieldHeaderMediaItem), new ID(_imageTemplateId)) { { new ID(_imageMimeTypeFieldId), _pngMimeType} });
            
            GenerateFakeItemsOfAPath(db, _defaultRootPath, Constants.Settings.PropertyImportSettings.DynamicDevelopmentsRootPath);
            GenerateFakeItemsOfAPath(db, _defaultRootPath, Constants.Settings.PropertyImportSettings.MHPDevelopmentsRootPath);

            var dynamicsDevelopmentsRootItem =
                db.GetItem(Constants.Settings.PropertyImportSettings.DynamicDevelopmentsRootPath);

            var dynamicDevItem = new DbItem("Dynamic Dev 1", _dynamicDevelopment1Id, Templates.DynamicDevelopment.Id)
                {{ Templates.DynamicDevelopment.Fields.DevelopmentIdFieldName, _sourceFieldDevelopmentArticleId}};

            dynamicDevItem.ParentID = dynamicsDevelopmentsRootItem.ID;
            db.Add(dynamicDevItem);

            var mhpDevelopmentsRootItem =
                db.GetItem(Constants.Settings.PropertyImportSettings.MHPDevelopmentsRootPath);

            var mhpDevItem = new DbItem("MHP Dev 1", _mhpDevelopmentId, Templates.MhpDevelopmentPage.Id)
            {
                {Templates.MhpDevelopmentPage.Fields.DynamicDevelopmentFieldName, dynamicDevItem.ID.ToString()},
                new DbItem("Properties", _mhpPropertyDataFolder)
                {
                    new DbItem("props", _mhpPropsFolder)
                }
            };

            mhpDevItem.ParentID = mhpDevelopmentsRootItem.ID;
            db.Add(mhpDevItem);
        }

        private void GenerateFakeItemsOfAPath(Db db, string defaultRootPath, string path)
        {
            var itemNames = path.Replace(defaultRootPath, string.Empty).Split('/').Where(x => !string.IsNullOrEmpty(x)).ToArray();

            DbItem parentItem = null;

            for (int i = 0; i < itemNames.Length; i++)
            {
                var itm = new DbItem(itemNames[i]);

                if (i == 0)
                {
                    parentItem = itm;
                    db.Add(itm);
                }

                else
                {
                    itm.ParentID = parentItem?.ID;
                    db.Add(itm);
                    parentItem = itm;
                }
            }
        }

        private PropertyItem GeneratePropertyItem()
        {
            return new PropertyItem()
            {
                SourceFieldBodyBulletPoints = _sourceFieldBodyBulletPoints,
                SourceFieldBodyText = _sourceFieldBodyText,
                SourceFieldBrochureArticles = _sourceFieldBrochureArticleIds,
                SourceFieldBrochureNumber = _sourceFieldBrochureNumber,
                SourceFieldDevelopmentArticleId = _sourceFieldDevelopmentArticleId,
                SourceFieldHeaderMediaItem = _sourceFieldHeaderMediaItem,
                SourceFieldPlotCode = _sourceFieldPlotCode,
                SourceFieldSiteCode = _sourceFieldSiteCode
            };
        }
    }
}
