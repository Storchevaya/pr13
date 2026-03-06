using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace pr13_1_Storchevaya
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Random rnd = new Random();
                int randCount = rnd.Next(1, 16);
                ArrayList list = new ArrayList();
                list.Add(4.5);
                list.Add(18);
                list.AddRange(new string[] { "Студент", "Петров" });
                Console.WriteLine("Исходный список:");
                foreach (object e in list)
                {
                    Console.WriteLine(e);
                }
                list.RemoveAt(0);
                list.Reverse();
                Console.WriteLine("Элемент с индексом 1 после удаления и переворота: " + list[1]);
                Console.WriteLine("Список после удаленияи переворота:");
                for (int i = 0; i < list.Count; i++)
                {
                    Console.WriteLine(list[i]);
                }
                ArrayList list1 = new ArrayList();
                for (int i = 0; i < randCount; i++)
                {
                    list1.Add(rnd.Next(1, 31));
                }
                Console.WriteLine("Новая колллекция:");
                foreach(object e in list1)
                {
                    Console.WriteLine(e);
                }
                Console.Write("Введите индекс (n1) для вставки новой коллекции: ");
                int n1 = int.Parse(Console.ReadLine());
                if(n1>=0 && n1<= list.Count)
                {
                    list.InsertRange(n1, list1);
                    Console.WriteLine($"Список после вставки на позицию {n1}:");
                    for (int i = 0; i < list.Count; i++)
                    {
                        Console.WriteLine($"[{i}] {list[i]}");
                    }
                }
                else
                {
                    Console.WriteLine("Индекс вне диапозона");
                    return;
                }
                ArrayList list2 = new ArrayList(list);
                Console.Write("Введите кол-во элементов для удаления (k): ");
                int k = int.Parse(Console.ReadLine());
                int n = n1 / 2;
                if(n>= 0 && n<list2.Count && k>0 && n+k <=list2.Count)
                {
                    list2.RemoveRange(n, k);
                    Console.WriteLine($"Удалено {k} элементов, начиная с индекса {n}");
                }
                else
                {
                    Console.WriteLine("Неверные параметры для удаления");
                    return;
                }
                Console.WriteLine("Итоговый список:");
                for(int i = 0; i < list2.Count; i++)
                {
                    Console.WriteLine($"[{i}] {list2[i]}");
                }
                Console.ReadLine();
            }
            catch
            {
                Console.WriteLine("Введены неверные данные");
            }
        }
    }
}
