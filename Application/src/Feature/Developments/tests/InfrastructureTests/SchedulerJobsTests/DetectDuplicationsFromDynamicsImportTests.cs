using BG.Feature.Developments.Infrastructure.SchedulerJobs;
using BG.Foundation.Utilities.Utils;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using Sitecore.Tasks;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Text;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.SchedulerJobsTests
{
    public class DetectDuplicationsFromDynamicsImportTests : IDisposable
    {

        private Db _db;
        private readonly IDateTimeWrapper _dateTimeWrapper;

        private const string TaskReportEmailTemplate = "Resources/DynamicsDuplicationsContent.html";

        private readonly DateTime _currentDate = new DateTime(1970, 1, 1, 0, 0, 0);
        private const string StartTime = "01:00";
        private const string EndTime = "02:00";
        private DateTime lastRun = new DateTime(1970, 1, 1, 0, 0, 0);


        public DetectDuplicationsFromDynamicsImportTests()
        {
            _db = new Db("master");
            _dateTimeWrapper = Substitute.For<IDateTimeWrapper>();
            _dateTimeWrapper.GetCurrentDateTime().Returns(_currentDate);

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<IDateTimeWrapper>().Returns(_dateTimeWrapper);
            DependencyResolver.SetResolver(dependencyResolver);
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
            _db?.Dispose();
            SiteContextFactory.Reset();
        }

        #region Scheduled Task Test

        [Fact]
        public void DetectDuplicationsFromDynamicsImport_IsNotMasterDb_TaskNotRun()
        {
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite", "web");
            using (new SiteContextSwitcher(siteContext))
            {
                //Arrange
                _db = new Db("web");
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItemDb = new DbItem("CommandItem", ID.NewID);
                commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart, StartTime);
                commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd, EndTime);
                _db.Add(commandItemDb);

                var schedulerItemDb = new DbItem("SchedulerItem", ID.NewID);
                _db.Add(schedulerItemDb);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);

                var DetectDuplicationsFromDynamicsImport = Substitute.For<DetectDuplicationsFromDynamicsImport>();

                DetectDuplicationsFromDynamicsImport.WhenForAnyArgs(x => x.RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>())).DoNotCallBase();
                DetectDuplicationsFromDynamicsImport.RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>()).Returns(new DataTable());

                // Act
                DetectDuplicationsFromDynamicsImport.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                DetectDuplicationsFromDynamicsImport.DidNotReceive().RunDBCheck(Guid.NewGuid(), Guid.NewGuid());
            }
        }

        [Fact]
        public void DetectDuplicationsFromDynamicsImport_WrongTimeFrameFormat_TaskNotRun()
        {
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                //Arrange
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItemDb = new DbItem("CommandItem", ID.NewID);
                commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart, "2:15");
                commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd, "14:7");
                _db.Add(commandItemDb);

                var schedulerItemDb = new DbItem("SchedulerItem", ID.NewID);
                _db.Add(schedulerItemDb);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);

                var DetectDuplicationsFromDynamicsImport = Substitute.For<DetectDuplicationsFromDynamicsImport>();

                DetectDuplicationsFromDynamicsImport.WhenForAnyArgs(x => x.RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>())).DoNotCallBase();
                DetectDuplicationsFromDynamicsImport.RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>()).Returns(new DataTable());

                // Act
                DetectDuplicationsFromDynamicsImport.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                _dateTimeWrapper.DidNotReceive().GetCurrentDateTime();
                DetectDuplicationsFromDynamicsImport.DidNotReceive().RunDBCheck(Guid.NewGuid(), Guid.NewGuid());
            }
        }

        [Fact]
        public void DetectDuplicationsFromDynamicsImport_LastRunCheck_TaskNotRun()
        {
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                //Arrange
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItemDb = new DbItem("CommandItem", ID.NewID);
                commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart, "01:00");
                commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd, "02:00");
                _db.Add(commandItemDb);

                var schedulerItemDb = new DbItem("SchedulerItem", ID.NewID);
                _db.Add(schedulerItemDb);

                _dateTimeWrapper.GetCurrentDateTime().Returns(new DateTime(1970, 1, 1, 1, 45, 0));
                lastRun = new DateTime(1970, 1, 1, 1, 15, 0);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);
                schedulerItem.LastRun.Returns(lastRun);

                var DetectDuplicationsFromDynamicsImport = Substitute.For<DetectDuplicationsFromDynamicsImport>();

                DetectDuplicationsFromDynamicsImport.WhenForAnyArgs(x => x.RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>())).DoNotCallBase();
                DetectDuplicationsFromDynamicsImport.RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>()).Returns(new DataTable());

                // Act
                DetectDuplicationsFromDynamicsImport.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                _dateTimeWrapper.Received(1).GetCurrentDateTime();
                DetectDuplicationsFromDynamicsImport.DidNotReceive().RunDBCheck(Guid.NewGuid(), Guid.NewGuid());
            }
        }

        [Fact]
        public void DetectDuplicationsFromDynamicsImport_SuccessfulTaskRun_PositiveResult()
        {
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                //Arrange
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItemDb = new DbItem("CommandItem", ID.NewID);
                commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart, "01:00");
                commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd, "02:00");
                _db.Add(commandItemDb);

                var schedulerItemDb = new DbItem("SchedulerItem", ID.NewID);
                _db.Add(schedulerItemDb);

                _dateTimeWrapper.GetCurrentDateTime().Returns(new DateTime(1970, 1, 31, 1, 45, 0));
                lastRun = new DateTime(1970, 1, 1, 1, 0, 0);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);
                schedulerItem.LastRun.Returns(lastRun);

                var DetectDuplicationsFromDynamicsImport = Substitute.ForPartsOf<DetectDuplicationsFromDynamicsImport>();

                MailMessage emailMessage = new MailMessage();
                emailMessage.From = new MailAddress("from@test.com");
                emailMessage.To.Add(new MailAddress("to@test.com"));
                emailMessage.Bcc.Add(new MailAddress("bcc@test.com"));
                emailMessage.Subject = "Test Subjectline";
                emailMessage.Body = "<h1>title</h1><p>test lorem ipsum</p>";

                DataTable[] emailContentData =
                {
                    new DataTable(),
                    new DataTable(),
                    PopulatDataTable()
                };

                DetectDuplicationsFromDynamicsImport.WhenForAnyArgs(x => x.BuildDataInfo()).DoNotCallBase();
                DetectDuplicationsFromDynamicsImport.BuildDataInfo().Returns(emailContentData);

                DetectDuplicationsFromDynamicsImport.WhenForAnyArgs(x => x.CheckPropertyPublished(Arg.Any<DataTable>())).DoNotCallBase();
                DetectDuplicationsFromDynamicsImport.CheckPropertyPublished(Arg.Any<DataTable>()).Returns(PopulatDataTable());

                DetectDuplicationsFromDynamicsImport.WhenForAnyArgs(x => x.GetFeedbackEmailData(Arg.Any<DataTable[]>(), Arg.Any<CommandItem>())).DoNotCallBase();
                DetectDuplicationsFromDynamicsImport.GetFeedbackEmailData(Arg.Any<DataTable[]>(), Arg.Any<CommandItem>()).Returns(emailMessage);

                // Act
                DetectDuplicationsFromDynamicsImport.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                _dateTimeWrapper.Received(1).GetCurrentDateTime();
                DetectDuplicationsFromDynamicsImport.Received(1).BuildDataInfo();
                DetectDuplicationsFromDynamicsImport.Received(1).GetFeedbackEmailData(Arg.Any<DataTable[]>(), Arg.Any<CommandItem>());
            }
        }

        #endregion

        #region BuildDataInfo() Tests

        [Fact]
        public void DetectDuplicationsFromDynamicsImport_BuildDataInfo_ReturnsDataArray()
        {
            // Arrange
            var DetectDuplicationsFromDynamicsImport = Substitute.ForPartsOf<DetectDuplicationsFromDynamicsImport>();

            DetectDuplicationsFromDynamicsImport.WhenForAnyArgs(x => x.RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>())).DoNotCallBase();
            DetectDuplicationsFromDynamicsImport.RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>()).Returns(new DataTable());

            // Act
            DetectDuplicationsFromDynamicsImport.BuildDataInfo();

            // Assert
            DetectDuplicationsFromDynamicsImport.Received(3).RunDBCheck(Arg.Any<Guid>(), Arg.Any<Guid>());
            DetectDuplicationsFromDynamicsImport.Received(1).CheckPropertyPublished(Arg.Any<DataTable>());
        }

        #endregion

        #region BuildEmailObject() Tests

        public static IEnumerable<object[]> BuildEmailObjectTestData()
        {
            StringBuilder EmailBodyHTML = HtmlContent();
            yield return new object[] { "from@test.com", "to@test.com", "Test Message Subjectline", "bcc@test.com", EmailBodyHTML };
            yield return new object[] { "from@test.com", "to@test.com", "Test Message Subjectline", "", EmailBodyHTML };
        }

        public static IEnumerable<object[]> BuildEmailObjectTestNegativeData()
        {
            StringBuilder EmailBodyHTML = HtmlContent();
            StringBuilder EmailBodyHTMLEmpty = new StringBuilder();
            yield return new object[] { "", "to@test.com", "Test Message Subjectline", "bcc@test.com", EmailBodyHTML };
            yield return new object[] { "from@test.com", "", "Test Message Subjectline", "bcc@test.com", EmailBodyHTML };
            yield return new object[] { "from@test.com", "to@test.com", "", "bcc@test.com", EmailBodyHTML };
            yield return new object[] { "from@test.com", "to@test.com", "Test Message Subjectline", "bcc@test.com", EmailBodyHTMLEmpty };
            yield return new object[] { "", "", "", "", EmailBodyHTMLEmpty };
        }

        [Theory]
        [MemberData(nameof(BuildEmailObjectTestData))]
        public void DetectDuplicationsFromDynamicsImport_BuildEmailObject_ReturnMailMessage(
            string emailFromAddress,
            string emailToAddress,
            string emailSubjectLine,
            string emailBCCAddress,
            StringBuilder emailBodyHTML
        )
        {
            // Arrange
            var DetectDuplicationsFromDynamicsImport = new DetectDuplicationsFromDynamicsImport();

            // Act
            var result = DetectDuplicationsFromDynamicsImport.BuildEmailObject(emailFromAddress, emailToAddress, emailSubjectLine, emailBCCAddress, emailBodyHTML);

            // Assert
            Assert.IsType<MailMessage>(result);
        }

        [Theory]
        [MemberData(nameof(BuildEmailObjectTestNegativeData))]
        public void DetectDuplicationsFromDynamicsImport_BuildEmailObject_ThrowsError(
            string emailFromAddress,
            string emailToAddress,
            string emailSubjectLine,
            string emailBCCAddress,
            StringBuilder emailBodyHTML
        )
        {
            // Arrange
            var DetectDuplicationsFromDynamicsImport = new DetectDuplicationsFromDynamicsImport();

            // Act

            // Assert
            var ex = Assert.Throws<ArgumentNullException>(() => DetectDuplicationsFromDynamicsImport.BuildEmailObject(emailFromAddress, emailToAddress, emailSubjectLine, emailBCCAddress, emailBodyHTML));
            Assert.Contains("is empty or null", ex.Message);
        }

        #endregion

        #region CheckPropertyPublished() Tests

        [Fact]
        public void DetectDuplicationsFromDynamicsImport_CheckPropertyPublished_ReturnsEmpty()
        {
            // Arrange
            var DetectDuplicationsFromDynamicsImport = new DetectDuplicationsFromDynamicsImport();
            DataTable emptyTable = new DataTable();

            // Act
            var result = DetectDuplicationsFromDynamicsImport.CheckPropertyPublished(emptyTable);

            // Assert
            Assert.Equal(0, result.Rows.Count);
        }

        [Fact]
        public void DetectDuplicationsFromDynamicsImport_CheckPropertyPublished_ReturnsPropCheckValue()
        {
            // Arrange
            var DetectDuplicationsFromDynamicsImport = Substitute.ForPartsOf<DetectDuplicationsFromDynamicsImport>();
            DetectDuplicationsFromDynamicsImport.WhenForAnyArgs(x => x.IsPropertyPublished(Arg.Any<string>())).DoNotCallBase();
            DetectDuplicationsFromDynamicsImport.IsPropertyPublished(Arg.Any<string>()).Returns(true);

            // Act
            DataTable tempDT = PopulatDataTable();
            var result = DetectDuplicationsFromDynamicsImport.CheckPropertyPublished(tempDT);

            // Assert
            Assert.Equal(10, result.Columns.Count);
        }

        #endregion

        #region Supporting Methods

        private static DataTable PopulatDataTable()
        {
            DataTable dt = new DataTable();
            string[] columnNames = { "Name", "ItemId", "Created", "Updated", "Version", "Language", "Value", "LastUpdateOn", "LastVersion" };
            List<string[]> dataColumns = new List<string[]> {
                new string[] { "D305", "55F4FAB9-F013-4D76-B12F-5E445232E14D", "10/29/21 9:36 AM", "10 / 29 / 21 9:36 AM", "1", "en", "027dd5255c5344cdbe7d69bf1927b179", "10/29/21 9:36 AM", "1"},
                new string[] { "D305", "FA99FF94-A29D-481F-BFC7-DD7E752A61E8", "9/3/21 4:11 AM", "9/3/21 4:11 AM", "1", "en", "027dd5255c5344cdbe7d69bf1927b179", "10/29/21 9:36 AM", "0" },
                new string[] { "P0261", "3F4DF526-382D-40DE-AB9E-0FF14B23A2E2", "10/29/21 9:05 AM", "10/29/21 9:05 AM", "1", "en", "04eeea77d637ec118c64000d3a0af846", "10/29/21 9:05 AM", "1" },
                new string[] { "P0261", "9ECB094E-A18B-445B-8AF5-4DD1CDE3E480", "10/28/21 10:29 AM", "10/28/21 10:29 AM", "1", "en", "04eeea77d637ec118c64000d3a0af846", "10/29/21 9:05 AM", "0" },
                new string[] { "K1601", "9404D262-5AC1-4B0B-822E-5DCE73472E22", "10/29/21 8:14 AM", "10/29/21 8:14 AM", "1", "en", "04f8167286ee49938f5c0e5e1b597f4b", "10/29/21 8:14 AM", "1" },
                new string[] { "K1601", "F803587C-A4F2-4F60-85CE-4E224A122B59", "9/2/21 11:22 PM", "9/2/21 11:22 PM", "1", "en", "04f8167286ee49938f5c0e5e1b597f4b", "10/29/21 8:14 AM", "0" },
                new string[] { "E601", "BE0756DB-AD28-4535-AAB8-CF3B1B38EF0A", "10/29/21 8:25 AM", "10/29/21 8:25 AM", "1", "en", "07bb1b3c05ca403c82c27c5519cfc51d", "10/29/21 8:25 AM", "1" },
                new string[] { "E601", "D93C3F97-7D4A-4FB3-AF47-63A487A8B323", "9/3/21 9:21 AM", "9/3/21 9:21 AM", "1", "en", "07bb1b3c05ca403c82c27c5519cfc51d", "10/29/21 8:25 AM", "0" }
            };

            dt.Clear();
            foreach (var column in columnNames)
            {
                dt.Columns.Add(column);
            }

            for (int i = 0; i < dataColumns.Count; i++)
            {
                int dataColumnCnt = 0;
                DataRow ravi = dt.NewRow();
                foreach (var row in dt.Columns)
                {
                    ravi[row.ToString()] = dataColumns[i][dataColumnCnt];
                    dataColumnCnt++;
                }
                dt.Rows.Add(ravi);
            }

            return dt;
        }

        private static StringBuilder HtmlContent()
        {
            StringBuilder fileContents = new StringBuilder();
            using (StreamReader Reader = new StreamReader(TaskReportEmailTemplate))
            {
                fileContents.Append(Reader.ReadToEnd());
            }
            return fileContents;
        }

        private static FakeSiteContext SetFakeContext(string culture, string extraRootPath = "", string database = "master")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["culture"] = culture,
                ["database"] = database,
                ["name"] = "BKWebsite"
            });
        }

        #endregion
    }
}
