using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.LambdaExpression
{
    internal class LambdaExpression
    {
        public static void LambdaMain()
        {
            string var1 = Slovo(); 
            string var2 = Slov(); 
            
            
            string Slovo()
            {
                return "Слово";
            }

            string Slov() => "Слово";
        }
        


    }
}
