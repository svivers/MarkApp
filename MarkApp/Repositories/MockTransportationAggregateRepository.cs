using Avalonia.Remote.Protocol;
using MarkApp.Common;
using MarkApp.Models.Aggregates.Transportation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarkApp.Repositories
{
    // супер простой и супер быстро сделанный
    public class MockTransportationAggregateRepository : ITransportationAggregateRepository
    {
        private readonly HashSet<TransportationAggregate> m_topRoots;
        private readonly HashSet<TransportationAggregate> m_allRoots; // everything except for leafs

        public MockTransportationAggregateRepository()
        {
            m_allRoots = new HashSet<TransportationAggregate>();
            m_topRoots = new HashSet<TransportationAggregate>();
        }

        // yes yes there is a way to do it faster and maaaaaybe i leaked some memory
        public Result<Error> Delete(PackageIdentifier id)
        {
            Stack<TransportationAggregate> agregates = new Stack<TransportationAggregate>();
            TransportationAggregate? current = null;

            // lookin for current node
            foreach (var root in m_topRoots)
                agregates.Push(root);


            while (agregates.Count > 0)
            {
                current = agregates.Pop();

                if (current.Identifier == id)
                    break;

                if (current.HasChildren)
                {
                    foreach (var child in current.Children)
                        agregates.Push(child);
                }
            }

            if (current == null || current.Identifier != id)
                return Errors.Repository.NOT_FOUNT;

            // deleting current and all children
            // just clearing them from the lists: possible memory leak since parent-child are still connected
            if (current.HasParent)
                current.Parent.RemoveChild(current);

            agregates.Clear();
            agregates.Push(current);

            while(agregates.Count > 0)
            {
                current = agregates.Pop();
                m_topRoots.Remove(current);
                m_allRoots.Remove(current);

                if (current.HasChildren)
                {
                    foreach (var child in current.Children)
                        agregates.Push(child);
                }
            }

            return Result<Error>.Valid();
        }

        public Result<TransportationAggregate, Error> Get(PackageIdentifier id)
        {
            // looks like ctrl+c ctrl+v from above?
            // it's because IT IS
            Stack<TransportationAggregate> agregates = new Stack<TransportationAggregate>();
            TransportationAggregate? current = null;

            foreach (var root in m_topRoots)
                agregates.Push(root);


            while (agregates.Count > 0)
            {
                current = agregates.Pop();

                if (current.Identifier == id)
                    break;

                if (current.HasChildren)
                {
                    foreach (var child in current.Children)
                        agregates.Push(child);
                }
            }

            if (current == null || current.Identifier != id)
                return Errors.Repository.NOT_FOUNT;

            return current;
        }

        public Result<ICollection<TransportationAggregate>, Error> GetAll()
        {
            return m_allRoots;
        }

        public Result<Error> Save(TransportationAggregate agregate)
        {
            if (!agregate.HasParent)
                if (!m_topRoots.Contains(agregate))
                    m_topRoots.Add(agregate);

            if (agregate.HasChildren)
                if (!m_allRoots.Contains(agregate))
                    m_allRoots.Add(agregate);

            return Result<Error>.Valid();
        }
    }
}
