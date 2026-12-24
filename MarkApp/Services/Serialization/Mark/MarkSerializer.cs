using System;
using System.Text;
using MarkApp.Models.Mark;
using MarkApp.Common;
using MarkApp.Common.FluentParsing;
using MarkApp.Common.FluentParsing.Splits;

namespace MarkApp.Services.Serialization.Mark
{
    public class MarkSerializer : ISerializationService<string, MarkingCode>
    {
        private readonly StrictParser<MarkField, char> m_parser;

        public MarkSerializer()
        {
            ISplit<MarkField, char> gtinSplit = new PrefixSplit<MarkField, char>(MarkField.Gtin, MarkField.Gtin.AI, MarkField.Gtin.Length);
            gtinSplit = new TrimSplit<MarkField, char>(gtinSplit, MarkField.Gtin.AI.Length, 0);

            ISplit<MarkField, char> serialSplit = new BetweenSplit<MarkField, char>(MarkField.Serial, MarkField.Serial.AI, MarkField.GS.AI);
            serialSplit = new TrimSplit<MarkField, char>(serialSplit, MarkField.Serial.AI.Length, MarkField.GS.AI.Length);

            ISplit<MarkField, char> cryptoKeySplit = new BetweenSplit<MarkField, char>(MarkField.CryptoKey, MarkField.CryptoKey.AI, MarkField.GS.AI);
            cryptoKeySplit = new TrimSplit<MarkField, char>(cryptoKeySplit, MarkField.CryptoKey.AI.Length, MarkField.GS.AI.Length);

            ISplit<MarkField, char> cryptoShortSplit = new BetweenSplit<MarkField, char>(MarkField.CryptoShort, MarkField.CryptoShort.AI, MarkField.GS.AI);
            cryptoShortSplit = new TrimSplit<MarkField, char>(cryptoShortSplit, MarkField.CryptoShort.AI.Length, MarkField.GS.AI.Length);

            ISplit<MarkField, char> cryptoValueSplit = new BetweenSplit<MarkField, char>(MarkField.CryptoValue, MarkField.CryptoValue.AI, MarkField.GS.AI);
            cryptoValueSplit = new TrimSplit<MarkField, char>(cryptoValueSplit, MarkField.CryptoValue.AI.Length, MarkField.GS.AI.Length);

            ISplit<MarkField, char> cryptoShortEnd = new PrefixSplit<MarkField, char>(MarkField.CryptoShort, MarkField.CryptoShort.AI);
            cryptoShortEnd = new TrimSplit<MarkField, char>(cryptoShortEnd, MarkField.CryptoShort.AI.Length, 0);

            ISplit<MarkField, char> cryptoValueEnd = new PrefixSplit<MarkField, char>(MarkField.CryptoValue, MarkField.CryptoValue.AI);
            cryptoValueEnd = new TrimSplit<MarkField, char>(cryptoValueEnd, MarkField.CryptoValue.AI.Length, 0);

            ISplit<MarkField, char> weightEnd = new PrefixSplit<MarkField, char>(MarkField.Weight, MarkField.Weight.AI, MarkField.Weight.Length);
            weightEnd = new TrimSplit<MarkField, char>(weightEnd, AIs.Mark.WEIGHT.Length, 0);

            ISplit<MarkField, char> end = TrySplit<MarkField, char>.Create()
                .Add(SplitSequence<MarkField, char>.Create().Add(cryptoShortSplit).Add(weightEnd).Build())
                .Add(SplitSequence<MarkField, char>.Create().Add(cryptoKeySplit).Add(cryptoValueSplit).Add(weightEnd).Build())
                .Add(SplitSequence<MarkField, char>.Create().Add(cryptoKeySplit).Add(cryptoValueEnd).Build())
                .Add(cryptoShortEnd)
                .Build();

            m_parser = StrictParser<MarkField, char>.Create()
                .Add(gtinSplit)
                .Add(serialSplit)
                .Add(end)
                .Build();
        }
        
        public Result<string, Error> Serialize(MarkingCode mark)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(AIs.Mark.GTIN);
            builder.Append(mark.Identifier.GTIN.AsString);
            builder.Append(AIs.Mark.SERIAL);
            builder.Append(mark.Identifier.Serial.AsString);
            builder.Append(AIs.Mark.GS);

            if (mark.Tail.IsShort)
            {
                builder.Append(AIs.Mark.CRYPTO_SHORT);
                builder.Append(mark.Tail.KeyAsString);
            }
            else
            {
                builder.Append(AIs.Mark.CRYPTO_KEY);
                builder.Append(mark.Tail.KeyAsString);
                builder.Append(AIs.Mark.GS);
                builder.Append(AIs.Mark.CRYPTO_VALUE);
                builder.Append(mark.Tail.ValueAsString);
            }

            if (mark.HasWeight)
            {
                builder.Append(AIs.Mark.GS);
                builder.Append(MarkField.Weight.AI);
                builder.Append(mark.Weight.AsString);
            }

            return builder.ToString();
        }

        public Result<MarkingCode, Error> Deserialize(string data)
        {
            CryptoTail? tail = null;
            Weight? weight = null;

            if (!m_parser.TryParse(data.AsMemory(), out FieldAccessor<MarkField, char> accessor))
                return Errors.Serialization.Mark.INVALID_FORMAT;

            if (!GTIN.TryParse(accessor[MarkField.Gtin].Value.ToString(), out GTIN? gtin))
                return Errors.Serialization.Mark.INVALID_GTIN;

            if (!SerialNumber.TryCreate(accessor[MarkField.Serial].Value.ToString(), out SerialNumber? serial))
                return Errors.Serialization.Mark.INVALID_SERIAL;

            if (!accessor[MarkField.CryptoShort].IsEmpty)
                if (CryptoTail.TryCreateShort(accessor[MarkField.CryptoShort].Value.ToString(), out tail))
                    { }

            if (!accessor[MarkField.CryptoValue].IsEmpty)
                if (CryptoTail.TryCreateFull(accessor[MarkField.CryptoKey].Value.ToString(), accessor[MarkField.CryptoValue].Value.ToString(), out tail))
                    { }

            if (!accessor[MarkField.Weight].IsEmpty)
                if (!Weight.TryParse(accessor[MarkField.Weight].Value.ToString(), out weight))
                    return Errors.Serialization.Mark.INVALID_WEIGHT;

            if (tail == null)
                return Errors.Serialization.Mark.INVALID_CRYPTO;

            MarkIdentifier identifier = new MarkIdentifier(gtin, serial);

            if (weight == null)
                return MarkingCode.Create(identifier, tail);
            else
                return MarkingCode.Create(identifier, tail, weight);
        }
    }
}
