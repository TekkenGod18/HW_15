using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_15
{
    interface ISeries
    {
        void SetStart(int x);
        int GetNext();
        void Reset();
    }

    public class ArithProgression : ISeries
    {
        private int start;
        private int current;
        private int step;

        public void SetStep(int s)
        {
            this.step = s;
        }

        public void SetStart(int x)
        {
            start = x;
            current = start;
        }

        public int GetNext()
        {
            current += step;
            return current;
        }

        public void Reset()
        {
            current = start;
        }
    }

    public class GeomProgression : ISeries
    {
        private int start;
        private int current;
        private int step;

        public void SetStep(int s)
        {
            this.step = s;
        }

        public void SetStart(int x)
        {
            start = x;
            current = start;
        }

        public int GetNext()
        {
            current *= step;
            return current;
        }

        public void Reset()
        {
            current = start;
        }
    }
}
