namespace Elements.Core.Tests
{
    [TestClass]
    public class IntegerRangeListTests
    {
        [TestMethod]
        public void TestIntegerRangeList()
        {
            // Build a simple list
            var list = new IntegerRangeList<string>();

            list.TryAdd("First", 0, 10);
            list.TryAdd("Second", 20, 5);

            // Test access
            for(int i = 0; i < 30; i++)
            {
                var gotItem = list.TryGetItemAt(i, out var item);

                if(i < 10)
                {
                    Assert.IsTrue(gotItem, "First item is available in indexes from 0 to 9");
                    Assert.AreEqual("First", item, false, $"[{i}] should be First");
                }    
                else if(i < 20)
                {
                    Assert.IsFalse(gotItem, "Empty gap between indexes 10 and 19");
                    Assert.AreEqual(null, item, false, $"[{i}] should be null");
                }
                else if(i < 25)
                {
                    Assert.IsTrue(gotItem, "Second item is available in indexes from 20 to 24");
                    Assert.AreEqual("Second", item, false, $"[{i}] should be Second");
                }
                else
                {
                    Assert.IsFalse(gotItem, "Nothing on index 25 and after");
                    Assert.AreEqual(null, item, false, $"[{i}] should be null");
                }
            }
        }
    }
}
