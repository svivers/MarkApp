using System;
using System.Collections.Generic;

namespace MarkApp.Models.Aggregates.Transportation
{
    // aka KITU
    public class TransportationAggregate
    {
        public const int MAX_CHILD_COUNT = 10_000;

        private readonly PackageIdentifier m_identifier;
        private HashSet<TransportationAggregate>? m_children;
        private TransportationAggregate? m_parent;

        public TransportationAggregate(PackageIdentifier identifier)
        {
            m_identifier = identifier;
            m_children = null;
            m_parent = null;
        }

        public PackageIdentifier Identifier => m_identifier;
        public TransportationAggregate Parent => (m_parent != null) ? m_parent : throw new InvalidOperationException("Does not have parent");
        public IReadOnlyCollection<TransportationAggregate> Children => (m_children != null) ? m_children : throw new InvalidOperationException("Does not have children");
        public int ChildCount => (m_children != null) ? m_children.Count : 0;
        public bool HasParent => m_parent != null;
        public bool HasChildren => m_children != null;

        public bool IsParentOf(TransportationAggregate child)
        {
            return child.m_parent == this;
        }

        public void AddChild(TransportationAggregate child)
        {
            if (m_children == null)
                m_children = new HashSet<TransportationAggregate>();

            if (m_children.Count == MAX_CHILD_COUNT)
                throw new InvalidOperationException($"Can only have {MAX_CHILD_COUNT} children");

            if (child.HasParent && !IsParentOf(child))
                throw new InvalidOperationException($"Remove other parent before assigning");

            if (m_children.Add(child))
                child.m_parent = this;
        }

        public void RemoveChild(TransportationAggregate child)
        {
            if (m_children == null)
                return;

            if (m_children.Remove(child))
                child.m_parent = null;
        }

        public void RemoveAllChildren()
        {
            if (m_children == null)
                return;

            foreach (var child in m_children)
                if (IsParentOf(child))
                    child.m_parent = null;

            m_children.Clear();
            m_children = null;
        }

        /// <summary>
        /// util memory stuff
        /// </summary>
        public void Resize(int count)
        {
            if (ChildCount > count)
            {
                m_children?.TrimExcess();
                return;
            }

            if (m_children == null)
                m_children = new HashSet<TransportationAggregate>();

            m_children.EnsureCapacity(count);
        }
    }
}
