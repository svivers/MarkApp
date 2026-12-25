using System;
using System.Collections.Generic;
using MarkApp.Common;
using MarkApp.Models.Aggregates.Transportation;

namespace MarkApp.Services.Aggregation
{
    public class AggregationResult
    {
        private readonly IReadOnlyCollection<TransportationAggregate> m_accepted;
        private readonly IReadOnlyCollection<TransportationAggregate> m_rejected;
        private readonly Error? m_reason;
        private readonly bool m_isSuccess;
        private readonly bool m_isPartialSuccess;

        public static AggregationResult Success(IReadOnlyCollection<TransportationAggregate> accepted) => 
            new AggregationResult(accepted, Array.Empty<TransportationAggregate>(), null, true, false);
        public static AggregationResult Failure(IReadOnlyCollection<TransportationAggregate> rejected, Error reason) => 
            new AggregationResult(Array.Empty<TransportationAggregate>(), rejected, reason, false, false);
        public static AggregationResult PartialSuccess(IReadOnlyCollection<TransportationAggregate> accepted, IReadOnlyCollection<TransportationAggregate> rejected, Error reason) =>
            new AggregationResult(accepted, rejected, reason, false, true);

        private AggregationResult(IReadOnlyCollection<TransportationAggregate> accepted, IReadOnlyCollection<TransportationAggregate> rejected, Error? reason, bool isSuccess, bool isPartialSuccess)
        {
            m_accepted = accepted;
            m_rejected = rejected;
            m_reason = reason;
            m_isSuccess = isSuccess;
            m_isPartialSuccess = isPartialSuccess;
        }

        public IReadOnlyCollection<TransportationAggregate> Accepted => m_accepted;
        public IReadOnlyCollection<TransportationAggregate> Rejected => m_rejected;
        public Error Reason => (m_reason != null) ? m_reason : throw new InvalidOperationException();
        public bool IsSuccess => m_isSuccess;
        public bool IsFail => !m_isSuccess;
        public bool IsPartialSuccess => m_isPartialSuccess;
    }
}
