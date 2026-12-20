using System.Collections.Generic;
using System.Linq;
using RDP_Portal;
using Xunit;

namespace RdpPortal.Tests
{
    public class GroupLayoutTests
    {
        [Fact]
        public void KeyOf_BlankName_IsUngroupedKey()
        {
            Assert.Equal(GroupLayout.UngroupedKey, GroupLayout.KeyOf(null, new[] { "Ops" }));
            Assert.Equal(GroupLayout.UngroupedKey, GroupLayout.KeyOf("   ", new[] { "Ops" }));
        }

        [Fact]
        public void KeyOf_MissingGroup_FallsBackToUngrouped()
        {
            Assert.Equal(GroupLayout.UngroupedKey, GroupLayout.KeyOf("Ghost", new[] { "Ops" }));
        }

        [Fact]
        public void KeyOf_MatchesCaseInsensitively_AndReturnsStoredName()
        {
            Assert.Equal("Ops", GroupLayout.KeyOf("OPS", new[] { "Ops" }));
        }

        [Fact]
        public void BuildGroupNodes_RealGroupNamedUngrouped_DoesNotSwallowUngroupedProfiles()
        {
            var nodes = GroupLayout.BuildGroupNodes(new[] { "未分组" }, new[] { "未分组", null });

            Assert.Equal(2, nodes.Count);
            Assert.Equal(new KeyValuePair<string, string>("未分组", "未分组"), nodes[0]);
            Assert.Equal(new KeyValuePair<string, string>(GroupLayout.UngroupedKey, "未分组"), nodes[1]);
        }

        [Fact]
        public void BuildGroupNodes_NoUngroupedNodeWhenEveryProfileHasRealGroup()
        {
            var nodes = GroupLayout.BuildGroupNodes(new[] { "Ops" }, new[] { "Ops" });

            Assert.Single(nodes);
            Assert.Equal("Ops", nodes[0].Key);
        }

        [Fact]
        public void BuildGroupNodes_AddsUngroupedLast()
        {
            var nodes = GroupLayout.BuildGroupNodes(new[] { "Zulu", "Alpha" }, new[] { "Alpha", "" });

            Assert.Equal(new[] { "Alpha", "Zulu", GroupLayout.UngroupedKey }, nodes.Select(n => n.Key).ToArray());
            Assert.Equal(GroupLayout.UngroupedDisplayName, nodes.Last().Value);
        }

        [Fact]
        public void BuildGroupNodes_DeduplicatesNamesIgnoringCaseAndSkipsBlanks()
        {
            var nodes = GroupLayout.BuildGroupNodes(new[] { "Ops", "ops", "  " }, new[] { "Ops" });

            Assert.Single(nodes);
        }
    }
}
