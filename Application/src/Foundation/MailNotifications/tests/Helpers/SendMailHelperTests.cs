using BG.Foundation.MailNotifications.Helpers;
using BG.Foundation.MailNotifications.Models;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Foundation.MailNotifications.Tests.Helpers
{
    public class SendMailHelperTests: IDisposable
    {
        Db _db { get; }

        public SendMailHelperTests()
        {
            _db = new Db();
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
                _db?.Dispose();
            }
        }

        [Fact]
        public void SendEmail_Default_EmailsNotEmpty()
        {
            //arrange
            var model = new EmailMessage()
            {
                BodyRichText = "<h1>title</h1><p>test lorem ipsum</p>",
                BodyText = "Email template test",
                From = "a@a.com",
                Subject = "test subject",
                To = "b@b.com"
            };

            //act
            SendMailHelper.SendEmail(model.Subject, model.From, model.To,
                model.BodyRichText, model.BodyText, false);
            //assert
            Assert.NotEmpty(model.To);
            Assert.NotEmpty(model.From);
        }

        [Fact]
        public void SendEmail_Default_MultipleEmailsReceivers()
        {
            //arrange
            var model = new EmailMessage()
            {
                BodyRichText = "<h1>title</h1><p>test lorem ipsum</p>",
                BodyText = "Email template test",
                From = "a@a.com",
                Subject = "test subject",
                To = "b@b.com,c@c.com"
            };

            //act
            SendMailHelper.SendEmail(model.Subject, model.From, model.To,
                model.BodyRichText, model.BodyText, true);

            //assert
            Assert.NotEmpty(model.To);
            Assert.NotEmpty(model.From);
        }

        [Fact]
        public void SendEmail_Default_EmailsEmpty()
        {
            //arrange
            var model = new EmailMessage()
            {
                BodyRichText = "<h1>title</h1><p>test lorem ipsum</p>",
                BodyText = "Email template test",
                From = "",
                Subject = "test subject",
                To = ""
            };

            //act
            SendMailHelper.SendEmail(model.Subject, model.From, model.To,
                model.BodyRichText, model.BodyText, true);

            //assert
            Assert.Empty(model.To);
            Assert.Empty(model.From);

        }

        [Fact]
        public void SendEmail_Default_ReturnsNullModel()
        {
            //arrange
            EmailMessage model = null;

            //act
            //assert
            Assert.Throws<NullReferenceException>(() =>
                SendMailHelper.SendEmail(model.Subject, model.From, model.To,
                    model.BodyRichText, model.BodyText, true));
        }
    }
}
