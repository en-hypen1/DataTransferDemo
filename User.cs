using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferDemo
{
    public class User
    {
        public int Id { get; set; }
        public String Emri { get; set; }
        public String Mbiemri { get; set; }
        public String Email { get; set; }
        public int Mosha { get; set; }
        public string Profesioni { get; set; }
        public string NgjyraPreferuar { get; set; }
        public DateTime DataRegjistrimit { get; set; }

        public String EmriPlote =>  $"{Emri} {Mbiemri}";
        public override string ToString()
        {
            return $"{EmriPlote} - {Profesioni}";
        }

    }
}
