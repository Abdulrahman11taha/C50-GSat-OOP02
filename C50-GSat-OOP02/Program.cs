using System.Collections;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region P01 Q1
            //Question 1
            //Answer the following questions: 
            //a) What is the difference between a class and a struct? 
            // 1. class is a Reference Type which stored in heap while struct is a value type stored in stack.
            //2.Class supports inheritance and can be null while srtuct doesn't supports inheritance and can not be null
            //3.struct is used in small data while class is used in big data
            //b) Why are classes more suitable than structs for large applications?
            // Classes are better for large apps because they are reference types, so different parts of the program can share and update the same object without copying all its data.
            #endregion

            #region P01 Q2
            //a) Which class is the parent class?    Shipment
            //b) Which class is the child class?        ExpressShipment
            //c) What members are inherited by ExpressShipment?         TrackingCode property , object ,To string , Equals 
            //d) Why is inheritance better than duplicating the same code in multiple classes? 
            //1.Code Reusability
            //2.Easy Maintenance
            //3.Clean & Scalable
            #endregion
        }
    }
}
