using System.Globalization;
#if DNXCORE50
using Xunit;
using Test = Xunit.FactAttribute;
using Assert = Newtonsoft.Json.Tests.XUnitAssert;
#else
using NUnit.Framework;
#endif

namespace Newtonsoft.Json.Tests.Issues
{
    [TestFixture]
    public class Issue3152
    {
        [Test]
        public void FloatDeserializationParsesDirectly()
        {
            string[] values =
            {
                "1.000000059604644775390625000000001",
                "7.038531e-26"
            };

            foreach (string value in values)
            {
                float expected = float.Parse(value, CultureInfo.InvariantCulture);

                Assert.AreEqual(expected, JsonConvert.DeserializeObject<float>(value));
                Assert.AreEqual(expected, JsonConvert.DeserializeObject<float[]>('[' + value + ']')[0]);
                Assert.AreEqual(expected, JsonConvert.DeserializeObject<float>('"' + value + '"'));
            }
        }

        [Test]
        public void NullableFloatPropertyDeserializationParsesDirectly()
        {
            const string value = "1.000000059604644775390625000000001";
            string json = "{\"Value\":" + value + ",\"Optional\":\"7.038531e-26\",\"Null\":null}";

            FloatTestClass result = JsonConvert.DeserializeObject<FloatTestClass>(json);

            Assert.AreEqual(float.Parse(value, CultureInfo.InvariantCulture), result.Value);
            Assert.AreEqual(float.Parse("7.038531e-26", CultureInfo.InvariantCulture), result.Optional);
            Assert.IsNull(result.Null);
        }

        [Test]
        public void FloatSpecialValues()
        {
            Assert.IsTrue(float.IsNaN(JsonConvert.DeserializeObject<float>("NaN")));
            Assert.AreEqual(float.PositiveInfinity, JsonConvert.DeserializeObject<float>("Infinity"));
            Assert.AreEqual(float.NegativeInfinity, JsonConvert.DeserializeObject<float>("-Infinity"));
            Assert.AreEqual(float.PositiveInfinity, JsonConvert.DeserializeObject<float>("1e40"));
            Assert.AreEqual(0f, JsonConvert.DeserializeObject<float>("1e-50"));
        }

        public class FloatTestClass
        {
            public float Value { get; set; }
            public float? Optional { get; set; }
            public float? Null { get; set; }
        }
    }
}
