using System.Numerics;

namespace Elements.Core.Tests
{
    [TestClass]
    public class GenericMathQuaternions
    {
        static T Add<T>(T a, T b) where T : IAdditionOperators<T, T, T> => a + b;
        static T Sub<T>(T a, T b) where T : ISubtractionOperators<T, T, T> => a - b;
        static T Negate<T>(T a) where T : IUnaryNegationOperators<T, T> => -a;
        static R Mul<T, U, R>(T a, U b) where T : IMultiplyOperators<T, U, R> => a * b;
        static R Div<T, U, R>(T a, U b) where T : IDivisionOperators<T, U, R> => a / b;

        static void AssertMatchesCoder<T>(T a, T b)
            where T : IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IUnaryNegationOperators<T, T>, IMultiplyOperators<T, T, T>
        {
            Assert.AreEqual(Coder<T>.Add(a, b), Add(a, b));
            Assert.AreEqual(Coder<T>.Sub(a, b), Sub(a, b));
            Assert.AreEqual(Coder<T>.Negate(a), Negate(a));
            Assert.AreEqual(Coder<T>.Mul(a, b), Mul<T, T, T>(a, b));
        }

        [TestMethod]
        public void OperationsMatchCoder()
        {
            AssertMatchesCoder(floatQ.Euler(10, 20, 30), floatQ.Euler(-40, 15, 70));
            AssertMatchesCoder(new floatQ(0.5f, -0.25f, 1.5f, 2f), floatQ.Identity);
            AssertMatchesCoder(new doubleQ(0.1, 0.2, 0.3, 0.9), new doubleQ(-0.5, 0.4, 0.1, 0.7));
        }

        [TestMethod]
        public void ScalarAndVectorOperations()
        {
            var f = floatQ.Euler(10, 20, 30);
            var d = new doubleQ(0.1, 0.2, 0.3, 0.9);

            Assert.AreEqual(Coder<floatQ>.Scale(f, 2.5f), Mul<floatQ, float, floatQ>(f, 2.5f));
            Assert.AreEqual(Coder<doubleQ>.Scale(d, 2.5f), Mul<doubleQ, double, doubleQ>(d, 2.5));
            Assert.AreEqual(d * 0.1, Mul<doubleQ, double, doubleQ>(d, 0.1));

            Assert.AreEqual(f / 7f, Div<floatQ, float, floatQ>(f, 7f));
            Assert.AreEqual(d / 0.7, Div<doubleQ, double, doubleQ>(d, 0.7));

            Assert.AreEqual(f * new float3(1, 2, 3), Mul<floatQ, float3, float3>(f, new float3(1, 2, 3)));
            Assert.AreEqual(d * new double3(1, 2, 3), Mul<doubleQ, double3, double3>(d, new double3(1, 2, 3)));
        }

        [TestMethod]
        public void FloatSpecialValues()
        {
            AssertMatchesCoder(new floatQ(float.PositiveInfinity, 2f, 3f, 1f), new floatQ(1f, 2f, 3f, 4f));
            AssertMatchesCoder(new floatQ(float.MaxValue, 1f, 1f, 1f), new floatQ(float.MaxValue, 1f, 1f, 1f));

            var f = new floatQ(float.NaN, 0f, 0f, 1f);
            var d = new doubleQ(double.NaN, 0, 0, 1);

            Assert.IsTrue(Coder<floatQ>.Add(f, floatQ.Identity).IsNaN && Add(f, floatQ.Identity).IsNaN);
            Assert.IsTrue(Coder<doubleQ>.Sub(d, doubleQ.Identity).IsNaN && Sub(d, doubleQ.Identity).IsNaN);
            Assert.IsTrue(Coder<floatQ>.Mul(f, floatQ.Identity).IsNaN && Mul<floatQ, floatQ, floatQ>(f, floatQ.Identity).IsNaN);
        }
    }
}
