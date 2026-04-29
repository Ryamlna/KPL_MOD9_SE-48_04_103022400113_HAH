using System;
using System.Collections.Generic;
using System.Text;


    public class Config
    {
        public string lang { get; set; }
        public TRANSFER transfer { get; set; }
        public Confirmation confirmation { get; set; }  
        public List<string> methods { get; set; }

        public Config()
        {

        }

        public Config(string lang, TRANSFER transfer, Confirmation confirmation, List<string> methods)
        {
            this.lang = lang;
            this.transfer = transfer;
            this.confirmation = confirmation;
            this.methods = methods;
        }   
    }


