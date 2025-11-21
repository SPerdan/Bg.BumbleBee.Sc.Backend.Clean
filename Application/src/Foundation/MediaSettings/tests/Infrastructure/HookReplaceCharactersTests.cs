using BG.Foundation.MediaSettings.Infrastructure;
using Sitecore.Resources.Media;
using Xunit;

namespace BG.Foundation.MediaSettings.Tests.Infrastructure
{
    public class HookReplaceCharactersTests
    {
        [Fact]
        public void HookReplaceCharactersTests_InitializeObject_NotNull()
        {
            var hookReplaceCharacters = new HookReplaceCharacters();

            hookReplaceCharacters.Initialize();

            Assert.NotNull(MediaManager.Creator);
        }
    }
}
