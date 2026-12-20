using System.Linq;
using RDP_Portal;
using Xunit;

namespace RdpPortal.Tests
{
    public class CsvProfilesTests
    {
        [Fact]
        public void Parse_Header_MapsColumnsAndSkipsExistingNames()
        {
            var text = "Name,Computer,Username,GroupName,DesktopWidth,DesktopHeight\n"
                     + "\"a\",\"h1\",\"u1\",\"Ops\",1920,1080\n"
                     + "\"A\",\"h2\",\"u2\",\"Ops\",1280,720\n";

            var rows = CsvProfiles.Parse(text, new[] { "a" }, out var skipped);

            Assert.Empty(rows);
            Assert.Equal(2, skipped);
        }

        [Fact]
        public void Parse_Header_MapsValues()
        {
            var text = "Name,Computer,Username,Domain,GroupName,DesktopWidth,DesktopHeight,ScreenMode,ColorDepth,AudioMode,RedirectPrinters,RedirectClipboard,RedirectDrives,RedirectPorts,RedirectSmartCards,PromptForCredentials\n"
                     + "\"p1\",\"host,1\",\"user\",\"dom\",\"Ops\",2560,1080,2,32,1,0,1,1,0,0,1\n";

            var rows = CsvProfiles.Parse(text, new string[0], out var skipped);

            Assert.Equal(0, skipped);
            var row = Assert.Single(rows);
            Assert.Equal("p1", row.Name);
            Assert.Equal("host,1", row.Computer);
            Assert.Equal("user", row.Username);
            Assert.Equal("dom", row.Domain);
            Assert.Equal("Ops", row.GroupName);
            Assert.Equal(2560, row.DesktopWidth);
            Assert.Equal(1080, row.DesktopHeight);
            Assert.Equal(2, row.ScreenMode);
            Assert.Equal(32, row.ColorDepth);
            Assert.Equal(1, row.AudioMode);
            Assert.Equal(0, row.RedirectPrinters);
            Assert.Equal(1, row.RedirectClipboard);
            Assert.Equal(1, row.PromptForCredentials);
        }

        [Fact]
        public void Parse_WithoutHeader_UsesExportColumnOrder()
        {
            var text = "\"p1\",\"h1\",\"u1\",\"d1\",\"G1\",1920,1080,1,24,0,1,1,0,0,0,0\n";

            var rows = CsvProfiles.Parse(text, new string[0], out var skipped);

            Assert.Equal(0, skipped);
            var row = Assert.Single(rows);
            Assert.Equal("p1", row.Name);
            Assert.Equal("G1", row.GroupName);
            Assert.Equal(1920, row.DesktopWidth);
        }

        [Fact]
        public void Parse_SkipsRowsMissingRequiredFields()
        {
            var text = "Name,Computer\n"
                     + "\"\",\"h1\"\n"
                     + "\"p2\",\"\"\n"
                     + "\"p3\",\"h3\"\n";

            var rows = CsvProfiles.Parse(text, new string[0], out var skipped);

            Assert.Equal(2, skipped);
            Assert.Equal("p3", Assert.Single(rows).Name);
        }

        [Fact]
        public void Parse_QuotedNewlineStaysInName()
        {
            var text = "Name,Computer\n\"line1\nline2\",\"h1\"\n";

            var rows = CsvProfiles.Parse(text, new string[0], out _);

            Assert.Equal("line1\nline2", Assert.Single(rows).Name);
        }

        [Fact]
        public void Parse_DuplicateInsideFile_KeepsFirst()
        {
            var text = "Name,Computer\n\"dup\",\"h1\"\n\"DUP\",\"h2\"\n";

            var rows = CsvProfiles.Parse(text, new string[0], out var skipped);

            Assert.Equal(1, skipped);
            Assert.Equal("h1", Assert.Single(rows).Computer);
        }
    }
}
