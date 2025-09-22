using NUnit.Framework;

namespace Zad1.Test
{
    public class OddNumberTests
    {
        public OddNumber foo = new OddNumber();

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1_From2To4_Expected3()
        {
            Assert.AreEqual(3, foo.FirstOddNumber(2, 4));
        }

        [Test]
        public void Test2_FromMinus8ToMinus2_ExpectedMinus7()
        {
            Assert.AreEqual(-7, foo.FirstOddNumber(-8, -2));
        }

        [Test]
        public void Test3_FromMinus1To2_ExpectedMinus1()
        {
            Assert.AreEqual(-1, foo.FirstOddNumber(-1, 2));
        }

        [Test]
        public void Test4_From6To2_Expected3()
        {
            Assert.AreEqual(3, foo.FirstOddNumber(6, 2));
        }
    }
}
