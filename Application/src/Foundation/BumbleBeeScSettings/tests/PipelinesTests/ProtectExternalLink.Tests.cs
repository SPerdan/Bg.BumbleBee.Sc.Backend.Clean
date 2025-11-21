using BG.Foundation.BumbleBeeScSettings.Pipelines;
using Sitecore.Shell.Controls.RichTextEditor.Pipelines.SaveRichTextContent;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.PipelinesTests
{
    public class ProtectExternalLinkTests
    {
        private const string HtmlStringNoATag = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam.";
        private const string HtmlStringATagInternal = "Lorem ipsum dolor sit amet, <a href=\"~/link.aspx?_id=6C0449CEB13E4572B32EEB8BEEEB6BC6&amp;_z=z/\" title=\"Test Title\">TEST LINK</a>, sed do.";
        private const string HtmlStringOneATagNoTargetAttr = "Lorem ipsum dolor sit amet, <a href=\"https://www.test.com/\" title=\"Test Title\">TEST LINK</a>, sed do eiusmod tempor.";
        private const string HtmlStringTwoATagNoTargetAttr = "Lorem ipsum dolor sit amet, <a href=\"https://www.test.com/\" title=\"Test Title\">TEST LINK</a>, sed do eiusmod tempor <a href=\"https://www.test.com/\" title=\"Test Title\">TEST LINK</a>.";
        private const string HtmlStringATagNoRelAttr = "<a href=\"https://www.test.com/\" target=\"_blank\" title=\"Test Title\">TEST LINK</a>";
        private const string HtmlStringATagWithRelAttr = "<a href=\"https://www.test.com/\" rel=\"nofollow  one two  three three\" target=\"_blank\" title=\"Test Title\" rel=\"nofollow  one two  three\">TEST LINK</a>";
        private const string HtmlStringATagWithEmptyRelAttr = "<a href=\"https://www.test.com/\" rel=\"nofollow  one two  three three\" target=\"_blank\" title=\"Test Title\" rel=\"\">TEST LINK</a>";

        private readonly SaveRichTextContentArgs richTextContentArgsNoATag = new SaveRichTextContentArgs(HtmlStringNoATag);

        [Fact]
        public void GetATagMatchCollection_IsNull()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            try
            {
                // Act
                protectExternalLink.GetATagMatchCollection(null);
            }
            catch (Exception ex)
            {
                // Assert
                Assert.True(ex.GetType() == typeof(System.NullReferenceException));
            }
        }

        [Fact]
        public void GetATagMatchCollection_NoLink()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            // Act
            var result = protectExternalLink.GetATagMatchCollection(richTextContentArgsNoATag);

            // Assert
            Assert.True(result.Count == 0);
        }

        public static IEnumerable<object[]> GetItems()
        {
            // Arrange
            var data = new List<object[]>
            {
                new object[] { new SaveRichTextContentArgs(HtmlStringOneATagNoTargetAttr) },
                new object[] { new SaveRichTextContentArgs(HtmlStringTwoATagNoTargetAttr) }
            };

            return data;
        }

        [Theory]
        [MemberData(nameof(GetItems))]
        public void GetATagMatchCollection_LinksPresent(SaveRichTextContentArgs args)
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            // Act
            var result = protectExternalLink.GetATagMatchCollection(args);

            // Assert
            Assert.True(result.Count > 0);
        }

        [Fact]
        public void IsInternalLink_IsNull()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            try
            {
                // Act
                protectExternalLink.IsInternalLink(null);
            }
            catch (Exception ex)
            {
                // Assert
                Assert.True(ex.GetType() == typeof(ArgumentNullException));
            }
        }

        [Fact]
        public void IsInternalLink_NoLink()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            // Act
            var result = protectExternalLink.IsInternalLink(HtmlStringNoATag);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsInternalLink_IsInternal()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            // Act
            var result = protectExternalLink.IsInternalLink(HtmlStringATagInternal);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void GetHref_IsNull()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            try
            {
                // Act
                protectExternalLink.GetHref(null);
            }
            catch (Exception ex)
            {
                // Assert
                Assert.True(ex.GetType() == typeof(ArgumentNullException));
            }
        }

        [Fact]
        public void GetHref_ReturnsNoRefs()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            // Act
            var result = protectExternalLink.GetHref(HtmlStringNoATag);

            // Assert
            Assert.True(string.IsNullOrEmpty(result));
        }

        [Fact]
        public void GetHref_ReturnsRefs()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            var test = protectExternalLink.GetMediaPrefixes();

            // Act
            var result = protectExternalLink.GetHref(HtmlStringOneATagNoTargetAttr);
            var expected = "https://www.test.com/";

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ExtendATagWithRelAttribute_NoRelAttr() 
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            // Act
            var result = protectExternalLink.ExtendATagWithRelAttribute(HtmlStringATagNoRelAttr);
            var expected = "<a rel=\"noopener noreferrer\" href=\"https://www.test.com/\" target=\"_blank\" title=\"Test Title\">TEST LINK</a>";

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ExtendATagWithRelAttribute_RelAttrPresent()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            // Act
            var result = protectExternalLink.ExtendATagWithRelAttribute(HtmlStringATagWithRelAttr);
            var expected = "<a href=\"https://www.test.com/\" target=\"_blank\" title=\"Test Title\" rel=\"nofollow one two three noopener noreferrer\">TEST LINK</a>";

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ExtendATagWithRelAttribute_EmptyRelAttrPresent()
        {
            // Arrange
            var protectExternalLink = new ProtectExternalLinkOverride();

            // Act
            var result = protectExternalLink.ExtendATagWithRelAttribute(HtmlStringATagWithEmptyRelAttr);
            var expected = "<a href=\"https://www.test.com/\" target=\"_blank\" title=\"Test Title\" rel=\"noopener noreferrer\">TEST LINK</a>";

            // Assert
            Assert.Equal(expected, result);
        }

    }
}