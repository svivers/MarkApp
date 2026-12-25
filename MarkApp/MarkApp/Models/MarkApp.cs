using MarkApp.Common.FluentParsing;
using MarkApp.Models.Aggregates.Transportation;
using MarkApp.Models.Mark;
using MarkApp.Services.Serialization.Mark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarkApp.Models
{
    public class MarkApp
    {
        // load KM from database
        // print
        // scan
        // verify - it's from db, it is not a duplicate, gtin length etc
        // mark it as applied
        // agregate it into user selected package (with max items)
        // finish the agregate
        // print lable
        // add to agregated list
        // stop
        // print A4

        // after stopping
        // user can manually close not filled packages
        // start over with not used KMs
        // print all not printed KMs
        // unpack the aggregation

        private List<MarkingCode> m_allCodes;
        private HashSet<MarkingCode> m_applied;
        private MarkSerializer m_serializer;

        private void Run()
        {
            for (int i = 0; i < m_allCodes.Count; i++)
                Print(m_allCodes[i]);
        }

        private void OnScanned(string read)
        {
            if (read == "no_read")
            {
                // activate rejector
                return;
            }

            MarkingCode mark = m_serializer.Deserialize(read);
            
            if (Validate(mark))
            {
                m_applied.Add(mark);
                m_packageAggregator.Aggregate(mark);
            }
            else
            {
                // activate rejector
            }
        }

        private bool Validate(MarkingCode mark)
        {

        }
    }

    public class StreamAggregator
    {
        private string m_packageType;
        private int m_itemCount;
        private TransportationAggregate? m_current;
        private List<TransportationAggregate> m_agregated;

        public void Aggregate(MarkingCode mark)
        {
            if (m_current == null) // create with settings
                m_current = new TransportationAggregate(new PackageIdentifier(m_packageType, Aggregates.AgregateType.SSCC));

            if (m_current.ChildCount == m_itemCount)
            {
                m_agregated.Add(m_current);
                m_current = new TransportationAggregate(new PackageIdentifier(m_packageType, Aggregates.AgregateType.SSCC)); // with settings
            }

            m_current.AddChild(mark);
        }
    }

    public class Validator
    {
        public bool IsValid(MarkingCode mark)
        {
            return true;
        }
    }

    public class ZplPrinter
    {
        public string m_template;

        public void Print(string zpl)
        {

        }
    }


}
