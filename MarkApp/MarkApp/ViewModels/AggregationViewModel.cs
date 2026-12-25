using MarkApp.Models.Aggregates.Transportation;
using ReactiveUI.Fody.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarkApp.ViewModels
{
    public class AggregationViewModel : ViewModelBase
    {
        [Reactive] public ObservableCollection<AggregationNode>? AggregateRoots { get; private set; }

        
        public AggregationViewModel()
        {
            TransportationAggregate root = new TransportationAggregate(new PackageIdentifier("______________root", IdentifierType.SSCC));
            root.AddChild(new TransportationAggregate(new PackageIdentifier("_________________root_1", IdentifierType.SSCC)));
            root.AddChild(new TransportationAggregate(new PackageIdentifier("_________________root_2", IdentifierType.SSCC)));
            root.AddChild(new TransportationAggregate(new PackageIdentifier("_________________root_3", IdentifierType.MarkIdentifier)));

            TransportationAggregate other = new TransportationAggregate(new PackageIdentifier("______________other", IdentifierType.SSCC));
            other.AddChild(new TransportationAggregate(new PackageIdentifier("________________other_1", IdentifierType.MarkIdentifier)));
            other.AddChild(new TransportationAggregate(new PackageIdentifier("________________other_2", IdentifierType.MarkIdentifier)));
            root.AddChild(other);
        
            AggregateRoots = new ObservableCollection<AggregationNode>();
            AggregateRoots.Add(new AggregationNode(root));
        }   
    }

    // todo refactoring
    public class AggregationNode
    {
        [Reactive] public string TypeTag { get; } // kitu/kigu
        [Reactive] public string AggregateType { get; } // sscc, mark, group
        [Reactive] public string AggregateId { get; } // just a string id
        [Reactive] public ObservableCollection<AggregationNode>? Children { get; private set; }

        public AggregationNode(TransportationAggregate aggregate)
        {
            switch (aggregate.Identifier.Type)
            {
                case IdentifierType.SSCC:
                    TypeTag = "КИТУ";
                    AggregateType = "SSCC";
                    break;
                case IdentifierType.MarkIdentifier:
                    TypeTag = "КМ";
                    AggregateType = string.Empty;
                    break;
            }

            AggregateId = aggregate.Identifier.Value;

            if (!aggregate.HasChildren)
            {
                Children = null;
                return;
            }

            // a little recursion
            Children = new ObservableCollection<AggregationNode>();

            foreach (var child in aggregate.Children)
            {
                Children.Add(new AggregationNode(child));
            }
        }
    }
}
