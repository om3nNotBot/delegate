using System;

namespace DelegateTask
{
    // 1. Delegate
    public delegate void Func(string str);

    // 2. MyClass
    class MyClass
    {
        private string text;

        public MyClass(string text)
        {
            this.text = text;
        }

        public void Space(string str)
        {
            Console.WriteLine(string.Join("_", str.ToCharArray()));
        }

        public void Reverse(string str)
        {
            char[] arr = str.ToCharArray();
            Array.Reverse(arr);
            Console.WriteLine(new string(arr));
        }
    }

    // 3. Run
    class Run
    {
        public void runFunc(Func funcDell, string str)
        {
            funcDell.Invoke(str);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter string:");
            var str = Console.ReadLine();

            MyClass cls = new MyClass(str);

            Func funcDell = cls.Space;
            funcDell += cls.Reverse;

            Run run = new Run();
            run.runFunc(funcDell, str);
        }
    }
}