using BG.Foundation.ExternalWebAPI.Attributes;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;
using BG.Foundation.ExternalWebAPI.Tests.Handlers;
using BG.Foundation.ExternalWebAPI.Tests.Models;
using BG.Foundation.MailNotifications.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NSubstitute;
using Sitecore.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;

namespace BG.Foundation.ExternalWebAPI.Tests.Helpers
{
	public static class ExternalWebApiHelper
	{
		public static string CreateTestJson()
		{
			var model = new RegisterInterestModel
			{
				DevId = ID.NewID.ToString(),
				DocDate = "2020-Nov-02",
				Email = "test@test.com",
				FirstName = "test",
				GdprEmail = true,
				GdprPhone = false,
				GdprPost = false,
				GdprpPptcDate = "2020-Nov-02",
				GdprText = true,
				Lastname = "test",
				Memo = "This person has made an enquiry",
				Phone = "111",
				ReferenceId = "NULL",
				Title = "testTitle",
				TrackTag = "utm_source=Online"
			};

			return JsonConvert.SerializeObject(model);
		}

		public static string CrateFakeJToken()
		{
			var model = new ContactInformation
			{
				ADB2CID = "yyyyyyyy-yyyy-yyyy-yyyyyyyyyyyy",
				Address1 = "address1",
				Address2 = "address2",
				Country = "Country",
				Email = "email@email.com",
				FirstName = "first name",
				LastName = "last name",
				Phone = "12344567890",
				Postcode = "post code",
				Title = "Mrs",
				TownCity = "town"
			};
			return JToken.FromObject(model).ToString();
		}

		public static ConfigModel CreateFakeConfig()
		{
			const string fakeConfig = "Url=https://localhost.com;Authority=null;RedirectUrl=http://dev.berkeley.local;ClientId=xxxxxxxx-xxxx-xxxx-xxxxxxxxxxxx;UserPrincipalName=UserForTests;Password=PaswordForTests;CallerObjectId=null;Version=9.1;MaxRetries=3;TimeoutInSeconds=180;";

			var model = new ConfigModel(fakeConfig);

			return model;

		}

		public static EmailMessage GetEmailModel()
		{
			return new EmailMessage()
			{
				BodyRichText = string.Empty,
				BodyText = "Email template test",
				From = "a@a.com",
				Subject = "test subject",
				To = "b@b.com"
			};
		}

		public static HttpClient SetFakeHttpClient(string data, bool throwException, ConfigModel configModel, HttpStatusCode statusCode = HttpStatusCode.OK)
		{
			var url = $"{configModel.Url}{Constants.DynamicsOData.Urls.ApiSegmentUrl}{configModel.Version}/";
			return SetFakeHttpClient(data, throwException, url, statusCode);
		}

		public static HttpClient SetFakeHttpClient(string data, bool throwException, string localUrl, HttpStatusCode statusCode = HttpStatusCode.OK)
		{
			var fakeHttpMessageHandler = new FakeHttpMessageHandler(new HttpResponseMessage
			{
				StatusCode = statusCode,
				Content = new StringContent(data, Encoding.UTF8,
					Constants.DynamicsOData.GeneralSetting.ApplicationJson)
			})
			{
				ThrowException = throwException
			};

			var fakeHttpClient = new HttpClient(fakeHttpMessageHandler)
			{
				BaseAddress = new Uri(localUrl)
			};

			var httpClientFactoryMock = Substitute.For<IHttpClientFactory>();
			httpClientFactoryMock.CreateClient().Returns(fakeHttpClient);

			return fakeHttpClient;
		}

		public static string BuildRequestUrl(string entityId)
		{
			var entity = AttributesExtensions.GetEntityName<ContactInformation, DynamicsEntityReferenceAttribute>();
			var selectQuery = AttributesExtensions.GetEntityJsonProperty<ContactInformation>();
			var requestUrl = new StringBuilder();
			if (!string.IsNullOrEmpty(entity))
			{
				requestUrl.Append($"{entity}({entityId})");
			}

			if (selectQuery.Any())
			{
				requestUrl.Append($"?$select={string.Join(",", selectQuery)}");
			}

			return requestUrl.ToString();
		}

		public static List<UserProperty> GetUserProperties()
		{
			return new List<UserProperty>
			{
				new UserProperty
				{
					EstBuildCompletionDate = DateTime.Parse("2021-01-04T00:00:00Z"),
					ContractSalesPrice = "700000",
					DevelopmentId = Guid.Parse("fbd862a8-4048-e911-a991-00224801ab04"),
					FinancePlotNumber = "505",
					MarketingPlotNumber = "M: 505",
					NoOfBedrooms = "4",
					PurchaseId = Guid.Parse("59d2ccf5-ba5f-ea11-a811-000d3a0ba110"),
					PurchaseStatus = 614020006,
					SiteCode = "S003",
					SquareFeet = 2637
				}
			};
		}

		public static string UserPropertiesReturnedData()
		{
			var properties = GetUserProperties();

			return JToken.FromObject(properties).ToString();
		}

		public static AdminPlusProperty MockedAdminPlusProperty(string categoryType)
		{
			const string propertyPlotCode = "p001";
			const string propertySiteCode = "a123";

			return new AdminPlusProperty()
			{
				Action = true,
				BuyingGuide = true,
				FillingCabinet = MockedAdminPlusFilingCabinets(categoryType),
				PlotCode = propertyPlotCode,
				OptionsAndChoicesDeadline = Convert.ToDateTime("1900-01-01T23:59:59Z"),
				LanguageCode = "en",
				LivingGuide = true,
				OptionsAndChoices = true,
				OptionsAndChoicesStatus = 0,
				SiteCode = propertySiteCode,
				UpgradeDeadline = Convert.ToDateTime("2021-03-16T23:59:59Z"),
				UpgradeStatus = 0,
				Upgrades = true
			};
		}

		private static List<AdminPlusFilingCabinet> MockedAdminPlusFilingCabinets(string categoryType)
		{
			var adminPlusFilingCabinets = new List<AdminPlusFilingCabinet>
			{
				ReservedAdminPlusFilingCabinet(),
				ExchangedAdminPlusFilingCabinet()
			};

			return adminPlusFilingCabinets.Where(q => q.Id.ToLower().Equals(categoryType.ToLower())).ToList();
		}

		public static AdminPlusFilingCabinet ReservedAdminPlusFilingCabinet()
		{
			return new AdminPlusFilingCabinet()
			{
				Id = "RESERVED",
				Title = "Reserved",
				Documents = new List<AdminPlusDocument>()
				{
					new AdminPlusDocument()
					{
						Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
						DownloadUrl =
							"https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
						FileSize = "10MB",
						Id = 124531,
						Title = "Test document 1",
						Type = "docx"
					},
					new AdminPlusDocument()
					{
						Date = Convert.ToDateTime("2021-04-06T11:27:17+01:00").ToString("dd MMMM yyyy h:mm tt"),
						DownloadUrl =
							"https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
						FileSize = "10MB",
						Id = 124494,
						Title = "kv-header-image",
						Type = "jpg"
					},
					new AdminPlusDocument()
					{
						Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
						DownloadUrl =
							"https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
						FileSize = "12MB",
						Id = 124531,
						Title = "Test document 2",
						Type = "docx"
					},
					new AdminPlusDocument()
					{
						Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
						DownloadUrl =
							"https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
						FileSize = "100MB",
						Id = 124531,
						Title = "Test document 3",
						Type = "docx"
					},
					new AdminPlusDocument()
					{
						Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
						DownloadUrl =
							"https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
						FileSize = "80MB",
						Id = 124531,
						Title = "Test document 4",
						Type = "docx"
					},
				}
			};
		}

		private static AdminPlusFilingCabinet ExchangedAdminPlusFilingCabinet()
		{
			return new AdminPlusFilingCabinet()
			{
				Id = "Exchange to completion",
				Title = "exchanged",
				Documents = new List<AdminPlusDocument>()
				{
					new AdminPlusDocument()
					{
						Date = Convert.ToDateTime("2020-10-12T16:21:05+01:00").ToString("dd MMMM yyyy h:mm tt"),
						DownloadUrl =
							"https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=111924&categorycode=EXCHANGETOCOMPLETION",
						FileSize = "30MB",
						Id = 124327,
						Title = "A430-391_CobhamHouseUpgrades",
						Type = "PDF"
					},
					new AdminPlusDocument()
					{
						Date = Convert.ToDateTime("2021-04-09T10:16:48+01:00").ToString("dd MMMM yyyy h:mm tt"),
						DownloadUrl =
							"https://www.berkeleygroup.co.uk/my-home-plus/property?propertyid=P0001&documentid=170204&categorycode=RESERVATIONTOEXCHANGE",
						FileSize = "101MB",
						Id = 124531,
						Title = "Test document 10",
						Type = "docx"
					},
				}
			};
		}

		public static string AdminPlusStatusReturnedData()
		{
			var status = new AdminPlusStatus()
			{
				Message = "ACCESSDENIED",
				Success = false
			};

			return JToken.FromObject(status).ToString();
		}

		public static AdminPlusOptionsAndChoices MockedAdminPlusOptionsAndChoices()
		{
			return new AdminPlusOptionsAndChoices()
			{
				Categories = MockedAdminPlusCategories(),
				Id = 10,
				SelectedStyleset = "blue",
				Status = 1,
				Styles = MockedAdminPlusStyles(),
				Message = "success",
				Success = true
			};
		}

		public static AdminPlusUpgrades MockedAdminPlusUpgrades()
		{
			return new AdminPlusUpgrades()
			{
				Id = 10,
				Upgrades = new List<AdminPlusUpgrade>(),
				Status = 1,
				Message = "success",
				Success = true
			};
		}

		private static List<AdminPlusStyle> MockedAdminPlusStyles()
		{
			return new List<AdminPlusStyle>()
			{
				new AdminPlusStyle()
				{
					Categories = MockedAdminPlusCategories(),
					Id = 7,
					Selected = true,
					Title = "test"
				}
			};
		}

		public static List<AdminPlusCategory> MockedAdminPlusCategories()
		{
			return new List<AdminPlusCategory>()
			{
				new AdminPlusCategory()
				{
					Id = 6,
					Image = "https://localhost/image.jpg",
					Options = new List<AdminPlusOption>()
					{
						new AdminPlusOption()
						{
							Description = "description",
							Id = 11,
							Image = "",
							Features = new List<AdminPlusFeature>()
							{
								new AdminPlusFeature()
								{
									Id=112,
									Image = "https://localhost/image2.jpg",
									PositionY = "112.3",
									PositionX = "100"
								}
							},
							Selected = true
						}
					},
					Selected = true,
					SelectedOption = "option 1",
					Status = 1,
					Text = "text",
					Title = "title",
					Message = "success",
					Success = true
				}
			};

		}

		public static AdminPlusSetScheme AdminPlusOptionAndChoicePostedScheme()
		{
			return new AdminPlusSetScheme()
			{
				CategoryId = 0,
				CategorySetId = 0,
				IsConfirmed = 0,
				Language = "en",
				OptionId = 0,
				PlotCode = "p111",
				SetTypeCode = "scheme",
				SiteCode = "s111",
				SubmittedByCustomer = 1,
				UserEmail = "investor1@gmail.com"
			};
		}
	}
}
