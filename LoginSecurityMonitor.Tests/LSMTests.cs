using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoginSecurityMonitor;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LoginSecurityMonitor.Tests
{
    [TestClass]
    public class LSMTests
    {

        // First Test: A valid IP is accepted
        [TestMethod]
        public void ValidIPTest()
        {
            Assert.IsTrue(InputValidator.IsValidIP("192.168.1.20"));
        }

        // Second Test: A number above 255 is rejected
        [TestMethod]
        public void IPLengthTest()
        {
            Assert.IsFalse(InputValidator.IsValidIP("256.1.1.1"));
        }

        // Third Test: An empty username throws the custom exception
        [TestMethod]
        public void EmptyUsernameExceptionTest()
        {
            LoginAttempt attempt = new LoginAttempt(1, "", new DateTime(2026, 11, 2), "192.168.1.31", false);

            Assert.ThrowsException<InvalidLoginException>(() => attempt.Validate());
        }

        // Fourth Test: Exactly 3 failures is flagged as "3 or more"
        [TestMethod]
        public void ThreeFailuresFlagTest()
        {
            DateTime time = new DateTime(2026, 11, 2, 9, 0, 0);
            List<LoginAttempt> attempts = new List<LoginAttempt>
            {
                new LoginAttempt(1, "Arman", time, "192.168.1.10", false),
                new LoginAttempt(2, "Arman", time.AddMinutes(1), "192.168.1.10", false),
                new LoginAttempt(3, "Arman", time.AddMinutes(2), "192.168.1.10", false)
            };

            List<SecurityAlert> alerts = new RepeatedFailureRule().Evaluate(attempts);

            Assert.AreEqual(1, alerts.Count);
            Assert.AreEqual("Arman", alerts[0].Subject);
        }

        // Fifth Test: Bubble Sort puts the numbers in order
        [TestMethod]
        public void BubbleSortTest()
        {
            List<int> numbers = new List<int> { 5, 3, 8, 1 };

            Sorter.BubbleSort(numbers);

            CollectionAssert.AreEqual(new List<int> { 1, 3, 5, 8 }, numbers);
        }
    }
}
