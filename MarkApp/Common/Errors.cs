namespace MarkApp.Common
{
    public static class Errors
    {
        public static class Repository
        {
            public static readonly Error SOME_SQL_FUCKING_ERROR_IDK = new Error("");
            public static readonly Error PARSING_ERROR = new Error("");
            public static readonly Error NOT_FOUNT = new Error("");
        }

        public static class Serialization
        {
            public static class Mark
            {
                public static readonly Error INVALID_FORMAT = new Error("");
                public static readonly Error INVALID_GTIN = new Error("");
                public static readonly Error INVALID_SERIAL = new Error("");
                public static readonly Error INVALID_CRYPTO = new Error("");
                public static readonly Error INVALID_WEIGHT = new Error("");
            }

            public static class SSCC
            {
                public static readonly Error INVALID_FORMAT = new Error("");
                public static readonly Error INVALID_CHARACTERS = new Error("");
                public static readonly Error INVALID_CHECK_SUM = new Error("");
            }
        }

        public static class Aggregation
        {
            public static readonly Error CHILD_LIMIT = new Error("");
            public static readonly Error CHILD_HAS_OTHER_PARENT = new Error("");
        }
    }
}
