using System;
using System.Text;
using MarkApp.Common;
using MarkApp.Common.FluentParsing;
using MarkApp.Common.FluentParsing.Splits;
using MarkApp.Models.Aggregates.SSCC;

namespace MarkApp.Services.Serialization.SSCC
{
    public class SsccSerializer : ISerializationService<string, Sscc>
    {
        private const int FIXED_LENGTH = 20;
        private readonly StrictParser<SsccField, char> m_parser;

        public SsccSerializer()
        {
            ISplit<SsccField, char> digitSplit = new PrefixSplit<SsccField, char>(SsccField.ExtentionDigit, AIs.KITU.SSCC.AsMemory(), 1);
            digitSplit = new TrimSplit<SsccField, char>(digitSplit, AIs.KITU.SSCC.Length, 0);
            ISplit<SsccField, char> prefixGs1Split = new LengthSplit<SsccField, char>(SsccField.PrefixGs1, PrefixGS1.DIGIT_COUNT);
            ISplit<SsccField, char> serialSplit = new LengthSplit<SsccField, char>(SsccField.SerialNumber, SerialNumber.DIGIT_COUNT);
            ISplit<SsccField, char> checkSplit = new LengthSplit<SsccField, char>(SsccField.CheckSum, 1);

            m_parser = StrictParser<SsccField, char>.Create()
                .Add(digitSplit)
                .Add(prefixGs1Split)
                .Add(serialSplit)
                .Add(checkSplit)
                .Build();
        }

        public Result<Sscc, Error> Deserialize(string data)
        {
            if (data.Length != FIXED_LENGTH)
                return Errors.Serialization.SSCC.INVALID_FORMAT;

            if (!m_parser.TryParse(data.AsMemory(), out FieldAccessor<SsccField, char> accessor))
                return Errors.Serialization.SSCC.INVALID_FORMAT;

            if (!int.TryParse(accessor[SsccField.ExtentionDigit].Value.Span, out int extentionDigit))
                return Errors.Serialization.SSCC.INVALID_CHARACTERS;

            if (!int.TryParse(accessor[SsccField.PrefixGs1].Value.Span, out int prefixGs1))
                return Errors.Serialization.SSCC.INVALID_CHARACTERS;

            if (!int.TryParse(accessor[SsccField.SerialNumber].Value.Span, out int serialNumber))
                return Errors.Serialization.SSCC.INVALID_CHARACTERS;

            if (!int.TryParse(accessor[SsccField.CheckSum].Value.Span, out int checkDigit))
                return Errors.Serialization.SSCC.INVALID_CHARACTERS;

            Sscc sscc = new Sscc(new ExtentionDigit(extentionDigit), new PrefixGS1(prefixGs1), new SerialNumber(serialNumber));

            if (sscc.CheckSum != checkDigit)
                return Errors.Serialization.SSCC.INVALID_CHECK_SUM;

            return sscc;
        }

        public Result<string, Error> Serialize(Sscc obj)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(AIs.KITU.SSCC);
            builder.Append(obj.AsString);
            return Result<string, Error>.Valid(builder.ToString());
        }
    }
}
