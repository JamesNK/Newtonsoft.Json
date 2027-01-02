#if NET8_0_OR_GREATER
using System;
using System.Globalization;
using System.Numerics;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Xunit;

namespace Newtonsoft.Json.Tests.Serialization
{
    public class FloatParsingTests
    {
#if NET8_0_OR_GREATER
        [Fact]
        public void JTokenReaderBigIntegerToFloat()
        {
            var reader = new JTokenReader(new JValue((object)new BigInteger(42)));
            Assert.Equal(42f, JsonSerializer.CreateDefault().Deserialize<float>(reader));
        }

#if HAVE_HALF
        [Fact]
        public void JTokenReaderHalfToFloat()
        {
            var reader = new JTokenReader(new JValue((object)(Half)1.5));
            Assert.Equal(1.5f, JsonSerializer.CreateDefault().Deserialize<float>(reader));
        }
#endif
#endif

        [Fact]
        public void DecimalFloatParseHandlingRejectsNonFinite()
        {
            var settings = new JsonSerializerSettings { FloatParseHandling = FloatParseHandling.Decimal };
            Assert.Throws<JsonReaderException>(() => JsonConvert.DeserializeObject<float>("NaN", settings));
        }

        [Fact]
        public void DeserializeQuotedFloatOverflow()
        {
            Assert.Equal(float.PositiveInfinity, JsonConvert.DeserializeObject<float>("\"1e39\""));
        }

        [Theory]
        [InlineData("1.000000059604644775390625000000001")]
        [InlineData("7.038531e-26")]
        [InlineData("1e39")]
        public void DeserializeFloatParsesSinglePrecisionDirectly(string input)
        {
            float expected = float.Parse(input, CultureInfo.InvariantCulture);

            Assert.Equal(expected, JsonConvert.DeserializeObject<float>(input));
            Assert.Equal(new[] { expected }, JsonConvert.DeserializeObject<float[]>("[" + input + "]"));
        }
    }
}
#endif
