using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doubly_Linked_List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tests.RunAll();

            BinNode<int> first = new BinNode<int>(4);
            BinNode<int> second = new BinNode<int>(20);
            BinNode<int> third = new BinNode<int>(30);

            first.SetRight(second);
            second.SetLeft(first);
            second.SetRight(third);
            third.SetLeft(second);

            Console.WriteLine("Forward:");
            BinNodeUtils.PrintForward(first);

            BinNode<int> last = BinNodeUtils.GetLast(first);
            Console.WriteLine("Backward:");
            BinNodeUtils.PrintBackward(last);
        }

    }
}
