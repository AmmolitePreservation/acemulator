using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;

namespace ACE.Server.Tests
{
    [TestClass]
    public class PlayerAccountIndexTests
    {
        [TestMethod]
        public void AMovedCharacterIsFiledUnderItsNewAccountOnly()
        {
            var index = new Dictionary<uint, Dictionary<uint, string>>
            {
                [5] = new Dictionary<uint, string> { [0x50000004] = "Kaehrabet", [0x50000005] = "Other" },
            };

            PlayerManager.FileUnderAccount(index, 0x50000004, 9, "Kaehrabet");

            CollectionAssert.AreEquivalent(new[] { 0x50000005u }, new List<uint>(index[5].Keys));
            CollectionAssert.AreEquivalent(new[] { 0x50000004u }, new List<uint>(index[9].Keys));
            Assert.AreEqual("Kaehrabet", index[9][0x50000004]);
        }

        [TestMethod]
        public void FilingUnderTheSameAccountReplacesTheEntry()
        {
            var index = new Dictionary<uint, Dictionary<uint, string>>
            {
                [5] = new Dictionary<uint, string> { [0x50000004] = "offline" },
            };

            PlayerManager.FileUnderAccount(index, 0x50000004, 5, "online");

            Assert.AreEqual(1, index.Count);
            Assert.AreEqual("online", index[5][0x50000004]);
        }
    }
}
