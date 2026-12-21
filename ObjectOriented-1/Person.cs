using System;
using System.CodeDom;

namespace ObjectOriented_1
{
    public class Person
    {
        //private DateTime _birthdate;

        //public void SetBirthdate(DateTime birthdate)
        //{
        //    this._birthdate = birthdate;
        //}

        //public DateTime GetBirthdate()
        //{
        //    return this._birthdate; 
        //}

        //****************************bolje preko propertya
        //private DateTime _birthdate;
        //public DateTime Birthdate
        //{
        //    get { return _birthdate; }
        //    set { _birthdate = value; }
        //}

        //ali najbolje preko autoimplemented propertya prop

        //public DateTime Birthdate { get; set; }//interno napravi compiler private field

        public string Name { get; set; }//prop code snipet, on pozadinski napravi privte field
        public string Username { get; set; }
        public DateTime Birthdate { get; private set; }// auto implemented property
        
        public Person(DateTime birthdate)//constructor
        {
            Birthdate = birthdate;
        }

        public int Age//property moze i bez set
        {
            get
            {
                var timeSpan = DateTime.Today - Birthdate;
                var years = timeSpan.Days / 365;
                return years;
            }
        }

        //ako zeliš datum rođendana definirati samo jednom onda private ispred set
        // ako radiš sa set onda to moraš napraviti cconstructor
           
    
      




    }       
}
