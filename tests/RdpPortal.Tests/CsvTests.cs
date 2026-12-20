using System.Linq;
using RDP_Portal;
using Xunit;

namespace RdpPortal.Tests
{
    public class CsvTests
    {
        [Fact]
        public void Parse_SplitsPlainFields()
        {
            var rows = Csv.Parse("a,b,c\n1,2,3\n");

            Assert.Equal(2, rows.Count);
            Assert.Equal(new[] { "a", "b", "c" }, rows[0]);
            Assert.Equal(new[] { "1", "2", "3" }, rows[1]);
        }

        [Fact]
        public void Parse_QuotedFieldKeepsComma()
        {
            var rows = Csv.Parse("\"host,with,comma\",b\n");

            Assert.Equal("host,with,comma", rows[0][0]);
            Assert.Equal("b", rows[0][1]);
        }

        [Fact]
        public void Parse_EscapedQuotesBecomeSingleQuote()
        {
            var rows = Csv.Parse("\"say \"\"hi\"\"\",x\n");

            Assert.Equal("say \"hi\"", rows[0][0]);
            Assert.Equal("x", rows[0][1]);
        }

        [Fact]
        public void Parse_NewlineInsideQuotesStaysInField()
        {
            var rows = Csv.Parse("\"line1\nline2\",b\n");

            Assert.Single(rows);
            Assert.Equal("line1\nline2", rows[0][0]);
            Assert.Equal("b", rows[0][1]);
        }

        [Fact]
        public void Parse_StripsBomAndHandlesCrlf()
        {
            var rows = Csv.Parse("\uFEFFa,b\r\nc,d\r\n");

            Assert.Equal(2, rows.Count);
            Assert.Equal(new[] { "a", "b" }, rows[0]);
            Assert.Equal(new[] { "c", "d" }, rows[1]);
        }

        [Fact]
        public void Parse_KeepsEmptyFields()
        {
            var rows = Csv.Parse("\"\",\"b\"\n");

            Assert.Equal("", rows[0][0]);
            Assert.Equal("b", rows[0][1]);
        }

        [Fact]
        public void Escape_ThenParse_RoundTripsTrickyValues()
        {
            var values = new[] { "plain", "a,b", "say \"hi\"", "line1\nline2", "" };
            var line = string.Join(",", values.Select(Csv.Escape));

            var rows = Csv.Parse(line);

            Assert.Single(rows);
            Assert.Equal(values, rows[0].ToArray());
        }
    }
}
