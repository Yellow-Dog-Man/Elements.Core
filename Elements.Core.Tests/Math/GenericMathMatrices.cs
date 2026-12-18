using System.Numerics;

namespace Elements.Core.Tests
{
    [TestClass]
    public class GenericMathMatrices
    {
        static bool Equal<T>(T a, T b) where T : IEqualityOperators<T, T, bool> => a == b;
        static bool NotEqual<T>(T a, T b) where T : IEqualityOperators<T, T, bool> => a != b;
        static T Negate<T>(T a) where T : IUnaryNegationOperators<T, T> => -a;
        static R Add<T, U, R>(T a, U b) where T : IAdditionOperators<T, U, R> => a + b;
        static R Sub<T, U, R>(T a, U b) where T : ISubtractionOperators<T, U, R> => a - b;
        static R Mul<T, U, R>(T a, U b) where T : IMultiplyOperators<T, U, R> => a * b;
        static R Div<T, U, R>(T a, U b) where T : IDivisionOperators<T, U, R> => a / b;

        static float[] Floats(int count, int seed) => Enumerable.Range(seed, count).Select(i => MathF.Sin(i) * 3f).ToArray();
        static double[] Doubles(int count, int seed) => Enumerable.Range(seed, count).Select(i => System.Math.Sin(i) * 3).ToArray();

        static void AssertMatchesCoder<T>(T a, T b)
            where T : IEqualityOperators<T, T, bool>, IUnaryNegationOperators<T, T>, IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>
        {
            Assert.AreEqual(Coder<T>.Add(a, b), Add<T, T, T>(a, b));
            Assert.AreEqual(Coder<T>.Sub(a, b), Sub<T, T, T>(a, b));
            Assert.AreEqual(Coder<T>.Mul(a, b), Mul<T, T, T>(a, b));
            Assert.AreEqual(Coder<T>.Negate(a), Negate(a));

            Assert.AreEqual(Coder<T>.Equals(a, b), Equal(a, b));
            Assert.AreEqual(Coder<T>.Equals(a, a), Equal(a, a));
            Assert.AreEqual(!Coder<T>.Equals(a, b), NotEqual(a, b));
            Assert.AreEqual(!Coder<T>.Equals(a, a), NotEqual(a, a));
        }

        static void AssertScalar<T, S>(T m, S s, T add, T sub, T mul, T div)
            where T : IAdditionOperators<T, S, T>, ISubtractionOperators<T, S, T>, IMultiplyOperators<T, S, T>, IDivisionOperators<T, S, T>
        {
            Assert.AreEqual(add, Add<T, S, T>(m, s));
            Assert.AreEqual(sub, Sub<T, S, T>(m, s));
            Assert.AreEqual(mul, Mul<T, S, T>(m, s));
            Assert.AreEqual(div, Div<T, S, T>(m, s));
        }

        [TestMethod]
        public void OperationsMatchCoder()
        {
            AssertMatchesCoder(new float2x2(Floats(4, 1)), new float2x2(Floats(4, 7)));
            AssertMatchesCoder(new float3x3(Floats(9, 1)), new float3x3(Floats(9, 7)));
            AssertMatchesCoder(new float4x4(Floats(16, 1)), new float4x4(Floats(16, 7)));
            AssertMatchesCoder(new double2x2(Doubles(4, 1)), new double2x2(Doubles(4, 7)));
            AssertMatchesCoder(new double3x3(Doubles(9, 1)), new double3x3(Doubles(9, 7)));
            AssertMatchesCoder(new double4x4(Doubles(16, 1)), new double4x4(Doubles(16, 7)));
        }

        static void AssertEqualityChecksEveryElement<T, E>(E[] values, Func<E[], T> create, Func<E, E> nudge) where T : IEqualityOperators<T, T, bool>
        {
            var matrix = create(values);
            Assert.IsTrue(Equal(matrix, create(values)));

            for (int i = 0; i < values.Length; i++)
            {
                var changed = (E[])values.Clone();
                changed[i] = nudge(changed[i]);
                var other = create(changed);

                Assert.AreEqual(Coder<T>.Equals(matrix, other), Equal(matrix, other));
                Assert.AreEqual(!Coder<T>.Equals(matrix, other), NotEqual(matrix, other));
            }
        }

        [TestMethod]
        public void EqualityChecksEveryElement()
        {
            AssertEqualityChecksEveryElement(Floats(4, 1), v => new float2x2(v), MathF.BitIncrement);
            AssertEqualityChecksEveryElement(Floats(9, 1), v => new float3x3(v), MathF.BitIncrement);
            AssertEqualityChecksEveryElement(Floats(16, 1), v => new float4x4(v), MathF.BitIncrement);
            AssertEqualityChecksEveryElement(Doubles(4, 1), v => new double2x2(v), System.Math.BitIncrement);
            AssertEqualityChecksEveryElement(Doubles(9, 1), v => new double3x3(v), System.Math.BitIncrement);
            AssertEqualityChecksEveryElement(Doubles(16, 1), v => new double4x4(v), System.Math.BitIncrement);
        }

        [TestMethod]
        public void ScalarOperations()
        {
            var f2 = new float2x2(Floats(4, 1));
            var f3 = new float3x3(Floats(9, 1));
            var f4 = new float4x4(Floats(16, 1));
            var d2 = new double2x2(Doubles(4, 1));
            var d3 = new double3x3(Doubles(9, 1));
            var d4 = new double4x4(Doubles(16, 1));

            AssertScalar(f2, 0.7f, f2 + 0.7f, f2 - 0.7f, Coder<float2x2>.Scale(f2, 0.7f), f2 / 0.7f);
            AssertScalar(f3, 0.7f, f3 + 0.7f, f3 - 0.7f, Coder<float3x3>.Scale(f3, 0.7f), f3 / 0.7f);
            AssertScalar(f4, 0.7f, f4 + 0.7f, f4 - 0.7f, Coder<float4x4>.Scale(f4, 0.7f), f4 / 0.7f);
            AssertScalar(d2, 0.7, d2 + 0.7, d2 - 0.7, d2 * 0.7, d2 / 0.7);
            AssertScalar(d3, 0.7, d3 + 0.7, d3 - 0.7, d3 * 0.7, d3 / 0.7);
            AssertScalar(d4, 0.7, d4 + 0.7, d4 - 0.7, d4 * 0.7, d4 / 0.7);
        }

        [TestMethod]
        public void VectorOperations()
        {
            var f2 = new float2x2(Floats(4, 1));
            var f3 = new float3x3(Floats(9, 1));
            var f4 = new float4x4(Floats(16, 1));
            var d2 = new double2x2(Doubles(4, 1));
            var d3 = new double3x3(Doubles(9, 1));
            var d4 = new double4x4(Doubles(16, 1));

            Assert.AreEqual(f2 * new float2(0.3f, -1.7f), Mul<float2x2, float2, float2>(f2, new float2(0.3f, -1.7f)));
            Assert.AreEqual(f3 * new float3(0.3f, -1.7f, 2.9f), Mul<float3x3, float3, float3>(f3, new float3(0.3f, -1.7f, 2.9f)));
            Assert.AreEqual(f3 * new float2(0.3f, -1.7f), Mul<float3x3, float2, float2>(f3, new float2(0.3f, -1.7f)));
            Assert.AreEqual(f4 * new float4(0.3f, -1.7f, 2.9f, 0.6f), Mul<float4x4, float4, float4>(f4, new float4(0.3f, -1.7f, 2.9f, 0.6f)));
            Assert.AreEqual(f4 * new float3(0.3f, -1.7f, 2.9f), Mul<float4x4, float3, float3>(f4, new float3(0.3f, -1.7f, 2.9f)));

            Assert.AreEqual(d2 * new double2(0.3, -1.7), Mul<double2x2, double2, double2>(d2, new double2(0.3, -1.7)));
            Assert.AreEqual(d3 * new double3(0.3, -1.7, 2.9), Mul<double3x3, double3, double3>(d3, new double3(0.3, -1.7, 2.9)));
            Assert.AreEqual(d3 * new double2(0.3, -1.7), Mul<double3x3, double2, double2>(d3, new double2(0.3, -1.7)));
            Assert.AreEqual(d4 * new double4(0.3, -1.7, 2.9, 0.6), Mul<double4x4, double4, double4>(d4, new double4(0.3, -1.7, 2.9, 0.6)));
            Assert.AreEqual(d4 * new double3(0.3, -1.7, 2.9), Mul<double4x4, double3, double3>(d4, new double3(0.3, -1.7, 2.9)));
        }

        [TestMethod]
        public void FloatSpecialValues()
        {
            var b = new float2x2(Floats(4, 7));
            var infinite = new float2x2(float.PositiveInfinity, float.MaxValue, 1f, 2f);
            var nan = new float2x2(float.NaN, 1f, 2f, 3f);
            var doubleNaN = new double2x2(double.NaN, 1, 2, 3);

            Assert.AreEqual(Coder<float2x2>.Add(infinite, infinite), Add<float2x2, float2x2, float2x2>(infinite, infinite));
            Assert.AreEqual(Coder<float2x2>.Sub(infinite, b), Sub<float2x2, float2x2, float2x2>(infinite, b));

            Assert.AreEqual(Coder<float2x2>.Equals(nan, nan), Equal(nan, nan));
            Assert.AreEqual(!Coder<float2x2>.Equals(nan, nan), NotEqual(nan, nan));
            Assert.AreEqual(Coder<double2x2>.Equals(doubleNaN, doubleNaN), Equal(doubleNaN, doubleNaN));

            Assert.IsTrue(Coder<float2x2>.Mul(nan, b).IsNaN && Mul<float2x2, float2x2, float2x2>(nan, b).IsNaN);
            Assert.IsTrue(Coder<double2x2>.Negate(doubleNaN).IsNaN && Negate(doubleNaN).IsNaN);
        }
    }
}
