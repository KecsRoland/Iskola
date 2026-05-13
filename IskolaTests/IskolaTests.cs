using Microsoft.VisualStudio.TestTools.UnitTesting;
using Iskola;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iskola.Tests
{
    [TestClass()]
    public class IskolaTests
    {
        [TestMethod()]
        public void AzonositoTestHelyes()
        {
            var gyerek = new Iskola(2023, 'b', "Kovacs Jozsef");
            var gyerek2 = new Iskola(2024, 'a', "Nagy Anna");
            var azonosito = gyerek.Azonosito();
            var azonosito2 = gyerek2.Azonosito();
            Assert.AreEqual("3bKovJoz", azonosito);
            Assert.AreEqual("4aNagAnn", azonosito2);
        }

        [TestMethod()]
        public void AzonositoTestHelytelen()
        {
            var gyerek = new Iskola(2023, 'b', "Kovacs Jozsef");
            var gyerek2 = new Iskola(2024, 'a', "Nagy Anna");
            var azonosito = gyerek.Azonosito();
            var azonosito2 = gyerek2.Azonosito();
            Assert.AreNotEqual("4bacssef", azonosito);
            Assert.AreNotEqual("3aNagyAnna", azonosito2);
        }
    }
}