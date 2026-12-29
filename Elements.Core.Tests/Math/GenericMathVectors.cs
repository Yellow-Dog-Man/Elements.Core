using System.Numerics;

namespace Elements.Core.Tests
{
    [TestClass]
    public class GenericMathVectors
    {
        static T Add<T>(T a, T b) where T : IAdditionOperators<T, T, T> => a + b;
        static T Sub<T>(T a, T b) where T : ISubtractionOperators<T, T, T> => a - b;

        static void AssertMatchesCoder<T>(T a, T b) where T : IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>
        {
            Assert.AreEqual(Coder<T>.Add(a, b), Add(a, b));
            Assert.AreEqual(Coder<T>.Sub(a, b), Sub(a, b));
        }

        [TestMethod]
        public void AddSubMatchCoder()
        {
            AssertMatchesCoder(new int2(3, -1), new int2(4, 1));
            AssertMatchesCoder(new uint3(5, 9, 2), new uint3(6, 5, 3));
            AssertMatchesCoder(new long4(5, 8, 9, 7), new long4(-9, 3, -2, 3));
            AssertMatchesCoder(new ulong2(8, 4), new ulong2(6, 2));
            AssertMatchesCoder(new float3(6.43f, -3.83f, 2.79f), new float3(5.02f, 8.84f, -1.97f));
            AssertMatchesCoder(new double4(1.69, -3.99, 3.75, 1.05), new double4(8.20, 9.74, -9.44, 5.92));
        }

        [TestMethod]
        public void IntegerOverflowWraps()
        {
            AssertMatchesCoder(new int2(int.MaxValue, int.MinValue), new int2(1, 1));
            AssertMatchesCoder(new uint2(uint.MaxValue, 0), new uint2(1, 1));
        }

        [TestMethod]
        public void FloatSpecialValues()
        {
            AssertMatchesCoder(new float2(float.PositiveInfinity, float.MaxValue), new float2(1f, float.MaxValue));
            AssertMatchesCoder(new double2(double.PositiveInfinity, double.MaxValue), new double2(1, double.MaxValue));

            var f = new float2(float.NaN, 0f);
            var d = new double2(double.NaN, 0);

            Assert.IsTrue(Coder<float2>.Add(f, float2.One).IsNaN && Add(f, float2.One).IsNaN);
            Assert.IsTrue(Coder<double2>.Sub(d, double2.One).IsNaN && Sub(d, double2.One).IsNaN);
        }

        [TestMethod]
        public void OnlyTypesWithArithmeticImplementTheInterfaces()
        {
            Assert.IsTrue(Coder<float3>.SupportsAddSub);
            Assert.IsTrue(typeof(IAdditionOperators<float3, float3, float3>).IsAssignableFrom(typeof(float3)));
            Assert.IsTrue(typeof(ISubtractionOperators<float3, float3, float3>).IsAssignableFrom(typeof(float3)));

            Assert.IsFalse(Coder<byte3>.SupportsAddSub);
            Assert.IsFalse(typeof(byte3).GetInterfaces().Any(i => i.Name.StartsWith("IAdditionOperators")));

            Assert.IsFalse(Coder<bool3>.SupportsAddSub);
            Assert.IsFalse(typeof(bool3).GetInterfaces().Any(i => i.Name.StartsWith("IAdditionOperators")));
        }
    }
}
