using Renderite.Shared;

namespace Elements.Core.Tests
{
    [TestClass]
    public class CoderOperations
    {
        static readonly float4x4 MatrixA = new float4x4(new float[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 });
        static readonly float4x4 MatrixB = new float4x4(new float[] { 2, 0, 1, 3, 1, 4, 0, 2, 5, 1, 2, 0, 3, 2, 1, 4 });
        static readonly floatQ RotationA = floatQ.Euler(10, 20, 30);
        static readonly floatQ RotationB = floatQ.Euler(-40, 15, 70);

        [TestMethod]
        public void TestEquals()
        {
            Assert.IsTrue(Coder<float>.Equals(float.NaN, float.NaN), conditionExpression: "NaN == NaN");
            Assert.IsTrue(Coder<double>.Equals(double.NaN, double.NaN), conditionExpression: "NaN == NaN");
            Assert.IsFalse(Coder<float3>.Equals(float3.NaN, float3.NaN), conditionExpression: "NaN != NaN");
            Assert.IsFalse(Coder<float>.Equals(0.1f, 0.2f));
            Assert.IsTrue(Coder<bool>.Equals(true, true));
            Assert.IsFalse(Coder<bool>.Equals(true, false));
            Assert.IsTrue(Coder<int>.Equals(7, 7));
            Assert.IsFalse(Coder<long>.Equals(7, 8));
            Assert.IsTrue(Coder<float2>.Equals(new float2(1, 2), new float2(1, 2)));
            Assert.IsFalse(Coder<float4>.Equals(new float4(1, 2, 3, 4), new float4(1, 2, 3, 5)));
            Assert.IsTrue(Coder<floatQ>.Equals(RotationA, RotationA));
            Assert.IsFalse(Coder<floatQ>.Equals(RotationA, RotationB));
            Assert.IsTrue(Coder<double3>.Equals(new double3(1, 2, 3), new double3(1, 2, 3)));
            Assert.IsFalse(Coder<int3>.Equals(new int3(1, 2, 3), new int3(1, 2, 4)));
            Assert.IsTrue(Coder<colorX>.Equals(new colorX(0.1f, 0.2f, 0.3f), new colorX(0.1f, 0.2f, 0.3f)));
            Assert.IsFalse(Coder<colorX>.Equals(new colorX(0.1f, 0.2f, 0.3f), new colorX(0.1f, 0.2f, 0.3f, 1f, ColorProfile.Linear)));
            Assert.IsTrue(Coder<float4x4>.Equals(MatrixA, MatrixA));
            Assert.IsFalse(Coder<float4x4>.Equals(MatrixA, MatrixB));
        }

        [TestMethod]
        public void TestArithmetic()
        {
            AssertArithmetic(1.5f, -0.25f, (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(1.5, -0.25, (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(12, -5, (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(12L, -5L, (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new float2(1, 2), new float2(-3, 0.5f), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new float3(1, 2, 3), new float3(-3, 0.5f, 4), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new float4(1, 2, 3, 4), new float4(-3, 0.5f, 4, 2), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new double2(1, 2), new double2(-3, 0.5), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new double3(1, 2, 3), new double3(-3, 0.5, 4), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new int2(1, 2), new int2(-3, 5), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new int3(1, 2, 3), new int3(-3, 5, 4), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new color(0.1f, 0.2f, 0.3f, 1f), new color(0.5f, 0.25f, 0.75f, 0.5f), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(new colorX(0.1f, 0.2f, 0.3f), new colorX(0.5f, 0.25f, 0.75f, 0.5f), (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(RotationA, RotationB, (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
            AssertArithmetic(MatrixA, MatrixB, (a, b) => a + b, (a, b) => a - b, (a, b) => a * b, a => -a);
        }

        [TestMethod]
        public void TestScale()
        {
            Assert.AreEqual(1.5f * 3f, Coder<float>.Scale(1.5f, 3f));
            Assert.AreEqual(1.5 * 3f, Coder<double>.Scale(1.5, 3f));
            Assert.AreEqual((int)(12 * 0.4f), Coder<int>.Scale(12, 0.4f));
            Assert.AreEqual(new float2(1, 2) * 0.5f, Coder<float2>.Scale(new float2(1, 2), 0.5f));
            Assert.AreEqual(new float3(1, 2, 3) * 0.5f, Coder<float3>.Scale(new float3(1, 2, 3), 0.5f));
            Assert.AreEqual(new float4(1, 2, 3, 4) * 0.5f, Coder<float4>.Scale(new float4(1, 2, 3, 4), 0.5f));
            Assert.AreEqual(new double3(1, 2, 3) * 0.5f, Coder<double3>.Scale(new double3(1, 2, 3), 0.5f));
            Assert.AreEqual(RotationA * 0.5f, Coder<floatQ>.Scale(RotationA, 0.5f));
            Assert.AreEqual(new colorX(0.1f, 0.2f, 0.3f) * 2f, Coder<colorX>.Scale(new colorX(0.1f, 0.2f, 0.3f), 2f));
            Assert.AreEqual(MatrixA * 2f, Coder<float4x4>.Scale(MatrixA, 2f));
        }

        [TestMethod]
        public void TestLerp()
        {
            Assert.AreEqual(MathX.Lerp(1f, 3f, 0.25f), Coder<float>.Lerp(1f, 3f, 0.25f));
            Assert.AreEqual(MathX.Lerp(1.0, 3.0, 0.25f), Coder<double>.Lerp(1.0, 3.0, 0.25f));
            Assert.AreEqual(MathX.Lerp(new float2(1, 2), new float2(3, 2), 0.25f), Coder<float2>.Lerp(new float2(1, 2), new float2(3, 2), 0.25f));
            Assert.AreEqual(MathX.Lerp(new float3(1, 2, 3), new float3(3, 2, 1), 0.25f), Coder<float3>.Lerp(new float3(1, 2, 3), new float3(3, 2, 1), 0.25f));
            Assert.AreEqual(MathX.Lerp(new float4(1, 2, 3, 4), new float4(4, 3, 2, 1), 0.25f), Coder<float4>.Lerp(new float4(1, 2, 3, 4), new float4(4, 3, 2, 1), 0.25f));
            Assert.AreEqual(MathX.Slerp(RotationA, RotationB, 0.25f), Coder<floatQ>.Lerp(RotationA, RotationB, 0.25f));
            Assert.AreEqual(MathX.Lerp(new colorX(0, 0, 0), new colorX(1, 1, 1), 0.25f), Coder<colorX>.Lerp(new colorX(0, 0, 0), new colorX(1, 1, 1), 0.25f));
            Assert.AreEqual(3f, Coder<float>.Lerp(1f, 3f, 1.5f));
            Assert.IsFalse(Coder<bool>.Lerp(false, true, 0.25f));
            Assert.IsTrue(Coder<bool>.Lerp(false, true, 0.75f));
        }

        [TestMethod]
        public void TestLerpUnclamped()
        {
            Assert.AreEqual(MathX.LerpUnclamped(1f, 3f, 1.5f), Coder<float>.LerpUnclamped(1f, 3f, 1.5f));
            Assert.AreEqual(MathX.LerpUnclamped(1.0, 3.0, 1.5f), Coder<double>.LerpUnclamped(1.0, 3.0, 1.5f));
            Assert.AreEqual(MathX.LerpUnclamped(new float2(1, 2), new float2(3, 2), 1.5f), Coder<float2>.LerpUnclamped(new float2(1, 2), new float2(3, 2), 1.5f));
            Assert.AreEqual(MathX.LerpUnclamped(new float3(1, 2, 3), new float3(3, 2, 1), 1.5f), Coder<float3>.LerpUnclamped(new float3(1, 2, 3), new float3(3, 2, 1), 1.5f));
            Assert.AreEqual(MathX.LerpUnclamped(new float4(1, 2, 3, 4), new float4(4, 3, 2, 1), 1.5f), Coder<float4>.LerpUnclamped(new float4(1, 2, 3, 4), new float4(4, 3, 2, 1), 1.5f));
            Assert.AreEqual(MathX.SlerpUnclamped(RotationA, RotationB, 1.5f), Coder<floatQ>.LerpUnclamped(RotationA, RotationB, 1.5f));
            Assert.AreEqual(MathX.LerpUnclamped(new colorX(0, 0, 0), new colorX(1, 1, 1), 1.5f), Coder<colorX>.LerpUnclamped(new colorX(0, 0, 0), new colorX(1, 1, 1), 1.5f));
        }

        [TestMethod]
        public void TestMinMaxClamp()
        {
            Assert.AreEqual(MathX.Min(1.5f, -0.25f), Coder<float>.Min(1.5f, -0.25f));
            Assert.AreEqual(MathX.Max(1.5f, -0.25f), Coder<float>.Max(1.5f, -0.25f));
            Assert.AreEqual(MathX.Clamp(1.5f, 0f, 1f), Coder<float>.Clamp(1.5f, 0f, 1f));
            Assert.AreEqual(MathX.Clamp(9, 0, 5), Coder<int>.Clamp(9, 0, 5));
            Assert.AreEqual(MathX.Min(new float3(1, 2, 3), new float3(-3, 0.5f, 4)), Coder<float3>.Min(new float3(1, 2, 3), new float3(-3, 0.5f, 4)));
            Assert.AreEqual(MathX.Max(new float3(1, 2, 3), new float3(-3, 0.5f, 4)), Coder<float3>.Max(new float3(1, 2, 3), new float3(-3, 0.5f, 4)));
            Assert.AreEqual(MathX.Clamp(new int2(-3, 9), int2.Zero, new int2(5, 5)), Coder<int2>.Clamp(new int2(-3, 9), int2.Zero, new int2(5, 5)));
        }

        static void AssertArithmetic<T>(T a, T b, Func<T, T, T> add, Func<T, T, T> sub, Func<T, T, T> mul, Func<T, T> negate)
        {
            Assert.AreEqual(add(a, b), Coder<T>.Add(a, b), $"{typeof(T).Name} Add");
            Assert.AreEqual(sub(a, b), Coder<T>.Sub(a, b), $"{typeof(T).Name} Sub");
            Assert.AreEqual(mul(a, b), Coder<T>.Mul(a, b), $"{typeof(T).Name} Mul");
            Assert.AreEqual(negate(a), Coder<T>.Negate(a), $"{typeof(T).Name} Negate");
        }
    }
}
