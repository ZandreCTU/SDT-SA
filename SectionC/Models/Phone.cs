using System;
using System.Collections.Generic;
using System.Text;

namespace SectionC.Models
{
    public class MobilePhone
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }

        public MobilePhone(int code, string name, int quantity)
        {
            Code = code;
            Name = name;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"Code: {Code}, Name: {Name}, Quantity: {Quantity}";
        }
    }

    public class MobilePhoneList
    {
        private List<MobilePhone> phones;

        public MobilePhoneList()
        {
            phones = new List<MobilePhone>();
        }

        public void Add(MobilePhone phone)
        {
            phones.Add(phone);
        }

        public void Remove(MobilePhone phone)
        {
            phones.Remove(phone);
        }

        public MobilePhone Find(int code)
        {
            return phones.Find(p => p.Code == code);
        }

        public List<MobilePhone> GetAllPhones()
        {
            return phones;
        }
    }
}
