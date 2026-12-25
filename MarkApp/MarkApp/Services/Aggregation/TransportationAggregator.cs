using System.Collections.Generic;
using MarkApp.Common;
using MarkApp.Models.Aggregates.Transportation;

namespace MarkApp.Services.Aggregation
{
    public class TransportationAggregator : IService
    {
        public TransportationAggregate Create(PackageIdentifier identifier) => new TransportationAggregate(identifier);

        public AggregationResult Aggregate(TransportationAggregate parent, IReadOnlyList<TransportationAggregate> children)
        {
            if (parent.ChildCount + children.Count >= TransportationAggregate.MAX_CHILD_COUNT)
                return AggregationResult.Failure(children, Errors.Aggregation.CHILD_LIMIT);

            parent.Resize(parent.ChildCount + children.Count);
            List<TransportationAggregate> accepted = new List<TransportationAggregate>(children.Count / 2);
            List<TransportationAggregate> rejected = new List<TransportationAggregate>(children.Count / 2);

            foreach (var child in children)
            {
                if (child.HasParent && !parent.IsParentOf(child))
                {
                    rejected.Add(child);
                    continue;
                }

                parent.AddChild(child);
                accepted.Add(child);
            }

            if (rejected.Count == 0)
                return AggregationResult.Success(accepted);
            else if (accepted.Count == 0)
                return AggregationResult.Failure(rejected, Errors.Aggregation.CHILD_HAS_OTHER_PARENT);
            else
                return AggregationResult.PartialSuccess(accepted, rejected, Errors.Aggregation.CHILD_HAS_OTHER_PARENT);
        }

        public AggregationResult Aggregate(TransportationAggregate parent, TransportationAggregate child)
        {
            if (parent.ChildCount + 1 >= TransportationAggregate.MAX_CHILD_COUNT)
                return AggregationResult.Failure(new TransportationAggregate[1] { child }, Errors.Aggregation.CHILD_LIMIT);

            if (child.HasParent && !parent.IsParentOf(child))
                return AggregationResult.Failure(new TransportationAggregate[1] { child }, Errors.Aggregation.CHILD_HAS_OTHER_PARENT);

            parent.AddChild(child);
            return AggregationResult.Success(new TransportationAggregate[1] { child });
        }

        public AggregationResult Separate(TransportationAggregate parent, TransportationAggregate child)
        {
            if (!parent.IsParentOf(child))
                return AggregationResult.Failure(new TransportationAggregate[1] { child }, Errors.Aggregation.CHILD_HAS_OTHER_PARENT);

            parent.RemoveChild(child);
            return AggregationResult.Success(new TransportationAggregate[1] { child });
        }

        public AggregationResult Separate(TransportationAggregate parent, IReadOnlyCollection<TransportationAggregate> children)
        {
            List<TransportationAggregate> accepted = new List<TransportationAggregate>(children.Count / 2);
            List<TransportationAggregate> rejected = new List<TransportationAggregate>(children.Count / 2);

            foreach (var child in children)
            {
                if (!parent.IsParentOf(child))
                {
                    rejected.Add(child);
                    continue;
                }

                parent.RemoveChild(child);
                accepted.Add(child);
            }

            if (accepted.Count == 0)
                return AggregationResult.Failure(rejected, Errors.Aggregation.CHILD_HAS_OTHER_PARENT);
            else if (rejected.Count == 0)
                return AggregationResult.Success(accepted);
            else
                return AggregationResult.PartialSuccess(accepted, rejected, Errors.Aggregation.CHILD_HAS_OTHER_PARENT);
        }

        public void ClearAgregation(TransportationAggregate parent)
        {
            parent.RemoveAllChildren();
        }
    }
}
