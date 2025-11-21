using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using NSubstitute;
using Sitecore;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpBuyingProcessServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpBuyingProcessService _mhpBuyingProcessService;
        private readonly ID _propertyItemId = ID.NewID;
        private readonly ID _buyingProcessDatasourceId = ID.NewID;
        private readonly ID _purchaseReservationStatusId = ID.NewID;
        private readonly ID _reservationStatusId = ID.NewID;
        private readonly ID _purchaseExchangeStatusId = ID.NewID;
        private readonly ID _exchangeStatusId = ID.NewID;
        private readonly ID _purchaseCompletionStatusId = ID.NewID;
        private readonly ID _completionStatusId = ID.NewID;
        private readonly ID _developmentPageId = ID.NewID;
        private readonly string _propertyName = "Property-01";
        private readonly string _propertySiteCode = "Q001";
        private readonly string _propertyPlotCode = "01";
        private readonly int _propertyPurchaseReservationStatus = 01;
        private readonly int _propertyPurchaseExchangeStatus = 02;
        private readonly int _propertyPurchaseCompletionStatus = 03;
        private readonly IMhpRepository _substituteRepository;
        private const string UserEmail = "a@a.com";

        public MhpBuyingProcessServiceTests()
        {
            _db = InitializeFakeDb();
            _substituteRepository = Substitute.For<IMhpRepository>();
            _substituteRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteRepository.GetOptionAndChoicesForProperty(UserEmail, _propertySiteCode, _propertyPlotCode).Returns(new AdminPlusProperty());

            Context.Item = _db.GetItem(_propertyItemId);
            _mhpBuyingProcessService = new MhpBuyingProcessService(_substituteRepository);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void MhpBuyingProcessServiceTests_GetBuyingProcessModel_Default_ReturnsValues()
        {
            
            using (RenderingContext.EnterContext(new Rendering() { Item = _db.GetItem(_buyingProcessDatasourceId) }))
            {
                var buyingProcessModel = _mhpBuyingProcessService.GetBuyingProcessModel(GetContactInformation(_propertyPurchaseExchangeStatus, _propertySiteCode, _propertyPlotCode));
                Assert.NotNull(buyingProcessModel);
                Assert.True(buyingProcessModel.SiteCode == _propertySiteCode);
                Assert.True(buyingProcessModel.PlotCode == _propertyPlotCode);
                Assert.False(buyingProcessModel.HasOptionsAndChoices);
            }
        }


        [Fact]
        public void MhpBuyingProcessServiceTests_GetBuyingProcessModel_For_Property_With_Options_And_Choices_ReturnsValues()
        {

            _substituteRepository.GetOptionAndChoicesForProperty(UserEmail, _propertySiteCode, _propertyPlotCode).Returns(GetPropertyWithOptions()); 
            
            using (RenderingContext.EnterContext(new Rendering() { Item = _db.GetItem(_buyingProcessDatasourceId) }))
            {
                var buyingProcessModel = _mhpBuyingProcessService.GetBuyingProcessModel(GetContactInformation(_propertyPurchaseExchangeStatus, _propertySiteCode, _propertyPlotCode));
                Assert.NotNull(buyingProcessModel);
                Assert.True(buyingProcessModel.SiteCode == _propertySiteCode);
                Assert.True(buyingProcessModel.PlotCode == _propertyPlotCode);
                Assert.True(buyingProcessModel.HasOptionsAndChoices);
            }
        }

        [Fact]
        public void MhpBuyingProcessServiceTests_GetBuyingProcessModel_DataSource_IsNull()
        {
            var buyingProcessModel = _mhpBuyingProcessService.GetBuyingProcessModel(new ContactInformation());
            Assert.NotNull(buyingProcessModel);
            Assert.Null(buyingProcessModel.SiteCode);
            Assert.Null(buyingProcessModel.PlotCode);
            Assert.False(buyingProcessModel.HasOptionsAndChoices);
            Assert.Null(buyingProcessModel.Tabs);
        }

        [Fact]
        public void MhpBuyingProcessServiceTests_GetBuyingProcessModel_DevelopmentPage_IsNull()
        {
            _db.GetItem(_developmentPageId).Delete();

            using (RenderingContext.EnterContext(new Rendering() { Item = _db.GetItem(_buyingProcessDatasourceId) }))
            {
                var buyingProcessModel = _mhpBuyingProcessService.GetBuyingProcessModel(new ContactInformation());
                Assert.NotNull(buyingProcessModel);
                Assert.True(buyingProcessModel.SiteCode == _propertySiteCode);
                Assert.True(buyingProcessModel.PlotCode == _propertyPlotCode);
                Assert.False(buyingProcessModel.HasOptionsAndChoices);
                Assert.NotNull(buyingProcessModel.Tabs);
                Assert.True(buyingProcessModel.Tabs.Any());
                Assert.True(string.IsNullOrEmpty(buyingProcessModel.Tabs.FirstOrDefault()?.ContactButtonLink));
            }
        }

        [Fact]
        public void MhpBuyingProcessServiceTests_GetBuyingProcessModel_ReturnsNoTabs()
        {
            _db.GetItem(_purchaseReservationStatusId).Delete();
            _db.GetItem(_purchaseExchangeStatusId).Delete();
            _db.GetItem(_purchaseCompletionStatusId).Delete();

            using (RenderingContext.EnterContext(new Rendering() { Item = _db.GetItem(_buyingProcessDatasourceId) }))
            {
                var buyingProcessModel = _mhpBuyingProcessService.GetBuyingProcessModel(new ContactInformation());
                Assert.NotNull(buyingProcessModel);
                Assert.True(buyingProcessModel.SiteCode == _propertySiteCode);
                Assert.True(buyingProcessModel.PlotCode == _propertyPlotCode);
                Assert.False(buyingProcessModel.HasOptionsAndChoices);
                Assert.NotNull(buyingProcessModel.Tabs);
                Assert.False(buyingProcessModel.Tabs.Any());
            }
        }

        [Fact]
        public void MhpBuyingProcessServiceTests_GetBuyingProcessModel_ContextSiteCode_IsNull()
        {
            var contextItem = Context.Item;

            contextItem.Editing.BeginEdit();
            contextItem.Fields[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode].Value = string.Empty;
            contextItem.Fields[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode].Value = string.Empty;
            contextItem.Editing.EndEdit();

            Context.Item = contextItem;

            using (RenderingContext.EnterContext(new Rendering() { Item = _db.GetItem(_buyingProcessDatasourceId) }))
            {
                var buyingProcessModel = _mhpBuyingProcessService.GetBuyingProcessModel(GetContactInformation(_propertyPurchaseReservationStatus, _propertySiteCode, _propertyPlotCode));
                Assert.NotNull(buyingProcessModel);
                Assert.True(buyingProcessModel.SiteCode == string.Empty);
                Assert.True(buyingProcessModel.PlotCode == string.Empty);
                Assert.False(buyingProcessModel.HasOptionsAndChoices);
                Assert.NotNull(buyingProcessModel.Tabs);
                Assert.True(buyingProcessModel.Tabs.Any());

                var tab = buyingProcessModel.Tabs.FirstOrDefault();
                Assert.NotNull(tab);
                Assert.NotNull(tab.PurchaseStatus);
                Assert.Null(tab.PurchaseStatus.Stage);
            }
        }

        [Fact]
        public void MhpBuyingProcessServiceTests_GetBuyingProcessModel_UserProperty_IsNull()
        {
            using (RenderingContext.EnterContext(new Rendering() { Item = _db.GetItem(_buyingProcessDatasourceId) }))
            {
                var buyingProcessModel = _mhpBuyingProcessService.GetBuyingProcessModel(GetContactInformation(_propertyPurchaseExchangeStatus, string.Empty, string.Empty));
                Assert.NotNull(buyingProcessModel);
                Assert.True(buyingProcessModel.SiteCode == _propertySiteCode);
                Assert.True(buyingProcessModel.PlotCode == _propertyPlotCode);
                Assert.False(buyingProcessModel.HasOptionsAndChoices);
                Assert.NotNull(buyingProcessModel.Tabs);
                Assert.True(buyingProcessModel.Tabs.Any());

                var tab = buyingProcessModel.Tabs.FirstOrDefault();
                Assert.NotNull(tab);
                Assert.NotNull(tab.PurchaseStatus);
                Assert.Null(tab.PurchaseStatus.Stage);
            }
        }

        private ContactInformation GetContactInformation(int? purchaseStatus, string siteCode, string plotCode)
        {
            var contactInformation = new ContactInformation()
            {
                UserProperties = new List<UserProperty>()
                {
                    new UserProperty()
                    {
                        PurchaseStatus = purchaseStatus,
                        SiteCode = siteCode,
                        FinancePlotNumber = plotCode
                    }
                }
            };

            return contactInformation;
        }

        private Db InitializeFakeDb()
        {
            var db = new Db();

            var myHomePlusPropertyPageTemplate = new DbTemplate(BG.Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                {
                    new DbField(Foundation.BaseTemplates.Templates.Base.PageTitle),
                    new DbField(Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode),
                    new DbField(Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode)
                };

            db.Add(myHomePlusPropertyPageTemplate);

            var buyingProcessTabTemplate = new DbTemplate(Templates.BuyingProcessTab.ID);
            buyingProcessTabTemplate.Fields.Add(new DbField(Templates.BuyingProcessTab.Fields.LeftContent));
            buyingProcessTabTemplate.Fields.Add(new DbField(Templates.BuyingProcessTab.Fields.RightContent));
            buyingProcessTabTemplate.Fields.Add(new DbField(Templates.BuyingProcessTab.Fields.PrimaryButtonLink));
            buyingProcessTabTemplate.Fields.Add(new DbField(Templates.BuyingProcessTab.Fields.ContactButtonLabel));
            buyingProcessTabTemplate.Fields.Add(new DbField(Templates.BuyingProcessTab.Fields.ShowContactButton));
            buyingProcessTabTemplate.Fields.Add(new DbField(Templates.BuyingProcessTab.Fields.PurchaseStatus));

            db.Add(buyingProcessTabTemplate);

            db.Add(new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", ID.NewID)
                {
                    new DbItem("Home", ID.NewID)
                    {
                        new DbItem("my-home", ID.NewID)
                        {
                            new DbItem("Developments", ID.NewID)
                            {
                                new DbItem("Development", _developmentPageId, Templates.Pages.MyHomePlusDevelopmentPage.ID)
                                {
                                    new DbItem(_propertyName, _propertyItemId,
                                        BG.Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                                    {
                                        {Foundation.BaseTemplates.Templates.Base.PageTitle, _propertyName},
                                        {
                                            Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode,
                                            _propertyPlotCode
                                        },
                                        {
                                            Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode,
                                            _propertySiteCode
                                        }
                                    },
                                    new DbItem("Meet The Team", ID.NewID, Templates.Pages.MyHomePlusMeetTheTeamPage.ID)
                                }
                            }
                        }
                    }
                }
            });

            db.Add(new DbItem("Buying Process DataSource Item", _buyingProcessDatasourceId, Templates.BuyingProcess.ID)
                {
                    new DbField(Templates.BuyingProcess.Fields.Tabs)
                    {
                        Value = _exchangeStatusId.ToString(),
                        Type = "MultilistField"
                    },
                    new DbItem("Reservation", _reservationStatusId, Templates.BuyingProcessTab.ID)
                    {
                        {Templates.BuyingProcessTab.Fields.LeftContent, "Left Content"},
                        {Templates.BuyingProcessTab.Fields.RightContent, "Right Content"},
                        {Templates.BuyingProcessTab.Fields.PrimaryButtonLink, "<link text=\"Options &amp; Choises\" linktype=\"external\" url=\"https://test.com\" anchor=\"\" target=\"\" />"},
                        {Templates.BuyingProcessTab.Fields.ContactButtonLabel, "Meet the team"},
                        {Templates.BuyingProcessTab.Fields.ShowContactButton,    "1"  },
                        { Templates.BuyingProcessTab.Fields.PurchaseStatus, _purchaseReservationStatusId.ToString() }
                    },
                    new DbItem("Exchange", _exchangeStatusId, Templates.BuyingProcessTab.ID)
                    {
                        {Templates.BuyingProcessTab.Fields.LeftContent, "Left Content"},
                        {Templates.BuyingProcessTab.Fields.RightContent, "Right Content"},
                        {Templates.BuyingProcessTab.Fields.PrimaryButtonLink, "<link text=\"Options &amp; Choises\" linktype=\"external\" url=\"https://test.com\" anchor=\"\" target=\"\" />"},
                        {Templates.BuyingProcessTab.Fields.ContactButtonLabel, "Meet the team"},
                        {Templates.BuyingProcessTab.Fields.ShowContactButton,    "1"  },
                        { Templates.BuyingProcessTab.Fields.PurchaseStatus, _purchaseExchangeStatusId.ToString() }
                    },
                    new DbItem("Completion", _completionStatusId, Templates.BuyingProcessTab.ID)
                    {
                        {Templates.BuyingProcessTab.Fields.LeftContent, "Left Content"},
                        {Templates.BuyingProcessTab.Fields.RightContent, "Right Content"},
                        {Templates.BuyingProcessTab.Fields.PrimaryButtonLink, "<link text=\"Options &amp; Choises\" linktype=\"external\" url=\"https://test.com\" anchor=\"\" target=\"\" />"},
                        {Templates.BuyingProcessTab.Fields.ContactButtonLabel, "Meet the team"},
                        {Templates.BuyingProcessTab.Fields.ShowContactButton,    "1"  },
                        { Templates.BuyingProcessTab.Fields.PurchaseStatus, _purchaseCompletionStatusId.ToString() }
                    }
                });
            db.Add(new DbItem("Reservation Status", _purchaseReservationStatusId)
                {
                    {Templates.PurchaseStatus.Fields.Text, "Reservation"},
                    {Templates.PurchaseStatus.Fields.Value, _propertyPurchaseReservationStatus.ToString()}
                });

            db.Add(new DbItem("Exchange Status", _purchaseExchangeStatusId)
            {
                {Templates.PurchaseStatus.Fields.Text, "Exchange"},
                {Templates.PurchaseStatus.Fields.Value, _propertyPurchaseExchangeStatus.ToString()}
            });

            db.Add(new DbItem("Completion Status", _purchaseCompletionStatusId)
            {
                {Templates.PurchaseStatus.Fields.Text, "Completion"},
                {Templates.PurchaseStatus.Fields.Value, _propertyPurchaseCompletionStatus.ToString()}
            });

            return db;
        }

        private AdminPlusProperty GetPropertyWithOptions()
        {
            var propertyModel = new AdminPlusProperty()
            {
                OptionsAndChoices = true
            };
            return propertyModel;
        }

    }
}
