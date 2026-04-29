using System;
using System.Collections.Generic;
using System.Text;


    public class TRANSFER
    {
        public int threshold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }


        public TRANSFER()
        {

        }

        public TRANSFER(int threshold, int low_fee, int high_fee)
        {
            this.threshold = threshold;
            this.low_fee = low_fee;
            this.high_fee = high_fee;
        }
    }

