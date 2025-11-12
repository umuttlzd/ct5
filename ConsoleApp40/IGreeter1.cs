using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp40;

public interface IGreeter1
{
    public string Greet(string name);
   
}

public class ConsoleGreeter:IGreeter1
{
    public string Greet(string name)
    {
        return "Hello," + name;
    }
}
