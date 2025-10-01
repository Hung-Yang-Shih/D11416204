// 資管系學生學習 C# 變數與資料型別範例 (共 50 筆)
// 每個範例都包含註解說明

using System;

class Program
{
    static void Main()
    {
        // 1. 整數型別 int
        int a = 10;
        Console.WriteLine($"int: {a}");

        // 2. 浮點型別 double
        double b = 3.14;
        Console.WriteLine($"double: {b}");

        // 3. 單精度浮點型別 float
        float c = 2.5f;
        Console.WriteLine($"float: {c}");

        // 4. 字元型別 char
        char d = 'A';
        Console.WriteLine($"char: {d}");

        // 5. 字串型別 string
        string e = "Hello";
        Console.WriteLine($"string: {e}");

        // 6. 布林型別 bool
        bool f = true;
        Console.WriteLine($"bool: {f}");

        // 7. 長整數型別 long
        long g = 1234567890L;
        Console.WriteLine($"long: {g}");

        // 8. 短整數型別 short
        short h = 32000;
        Console.WriteLine($"short: {h}");

        // 9. 無號整數型別 uint
        uint i = 4000000000;
        Console.WriteLine($"uint: {i}");

        // 10. 無號長整數型別 ulong
        ulong j = 9000000000000000000;
        Console.WriteLine($"ulong: {j}");

        // 11. 無號短整數型別 ushort
        ushort k = 65000;
        Console.WriteLine($"ushort: {k}");

        // 12. 十六進位表示法
        int l = 0xFF;
        Console.WriteLine($"Hex int: {l}");

        // 13. 二進位表示法
        int m = 0b1010;
        Console.WriteLine($"Binary int: {m}");

        // 14. 科學記號
        double n = 1.2e3;
        Console.WriteLine($"Scientific double: {n}");

        // 15. 變數宣告後賦值
        int o;
        o = 5;
        Console.WriteLine($"Assigned int: {o}");

        // 16. 常數 const
        const double PI = 3.14159;
        Console.WriteLine($"const double: {PI}");

        // 17. var 自動型別推斷
        var p = "自動型別";
        Console.WriteLine($"var: {p}");

        // 18. Nullable 型別
        int? q = null;
        Console.WriteLine($"Nullable int: {q}");

        // 19. 轉型 (int 轉 double)
        int r = 7;
        double s = r;
        Console.WriteLine($"int to double: {s}");

        // 20. 顯式轉型 (double 轉 int)
        double t = 8.9;
        int u = (int)t;
        Console.WriteLine($"double to int: {u}");

        // 21. 字串轉 int
        string v = "123";
        int w = int.Parse(v);
        Console.WriteLine($"string to int: {w}");

        // 22. int 轉字串
        int x = 456;
        string y = x.ToString();
        Console.WriteLine($"int to string: {y}");

        // 23. bool 轉字串
        bool z = false;
        string aa = z.ToString();
        Console.WriteLine($"bool to string: {aa}");

        // 24. 字元轉 int
        char ab = 'B';
        int ac = ab;
        Console.WriteLine($"char to int: {ac}");

        // 25. int 轉 char
        int ad = 67;
        char ae = (char)ad;
        Console.WriteLine($"int to char: {ae}");

        // 26. 字串插值
        string af = $"數值: {a}, 字元: {d}";
        Console.WriteLine($"String interpolation: {af}");

        // 27. 字串連接
        string ag = "Hello" + " " + "World";
        Console.WriteLine($"String concat: {ag}");

        // 28. 字串長度
        string ah = "資管";
        Console.WriteLine($"String length: {ah.Length}");

        // 29. 字串分割
        string ai = "A,B,C";
        string[] aj = ai.Split(',');
        Console.WriteLine($"String split: {aj[0]}, {aj[1]}, {aj[2]}");

        // 30. 字串轉大寫
        string ak = "abc";
        Console.WriteLine($"ToUpper: {ak.ToUpper()}");

        // 31. 字串轉小寫
        string al = "DEF";
        Console.WriteLine($"ToLower: {al.ToLower()}");

        // 32. 字串去除空白
        string am = "  資管  ";
        Console.WriteLine($"Trim: {am.Trim()}");

        // 33. 字串包含判斷
        string an = "Hello World";
        Console.WriteLine($"Contains 'World': {an.Contains("World")}");

        // 34. 字串取子字串
        string ao = "資管系";
        Console.WriteLine($"Substring: {ao.Substring(0, 2)}");

        // 35. 字串取字元
        string ap = "Hello";
        Console.WriteLine($"Char at 1: {ap[1]}");

        // 36. 字串格式化
        string aq = string.Format("數值:{0}, 字元:{1}", a, d);
        Console.WriteLine($"String format: {aq}");

        // 37. 變數交換
        int ar = 1, as_ = 2;
        (ar, as_) = (as_, ar);
        Console.WriteLine($"Swap: ar={ar}, as_={as_}");

        // 38. 陣列宣告
        int[] at = { 1, 2, 3 };
        Console.WriteLine($"Array: {at[0]}, {at[1]}, {at[2]}");

        // 39. 陣列長度
        Console.WriteLine($"Array length: {at.Length}");

        // 40. 多維陣列
        int[,] au = { { 1, 2 }, { 3, 4 } };
        Console.WriteLine($"2D Array: {au[0, 1]}");

        // 41. List 宣告
        var av = new System.Collections.Generic.List<int> { 5, 6, 7 };
        Console.WriteLine($"List: {av[0]}, {av[1]}, {av[2]}");

        // 42. List 新增元素
        av.Add(8);
        Console.WriteLine($"List add: {av[3]}");

        // 43. List 移除元素
        av.Remove(6);
        Console.WriteLine($"List remove: {string.Join(",", av)}");

        // 44. Dictionary 宣告
        var aw = new System.Collections.Generic.Dictionary<string, int>();
        aw["資管"] = 100;
        Console.WriteLine($"Dictionary: {aw["資管"]}");

        // 45. Dictionary 判斷鍵
        Console.WriteLine($"ContainsKey: {aw.ContainsKey("資管")}");

        // 46. Dictionary 取值
        int ax;
        aw.TryGetValue("資管", out ax);
        Console.WriteLine($"TryGetValue: {ax}");

        // 47. Enum 宣告
        Day ay = Day.Monday;
        Console.WriteLine($"Enum: {ay}");

        // 48. Enum 轉 int
        int az = (int)Day.Tuesday;
        Console.WriteLine($"Enum to int: {az}");

        // 49. Enum 轉字串
        string ba = Day.Wednesday.ToString();
        Console.WriteLine($"Enum to string: {ba}");

        // 50. 使用 dynamic 型別
        dynamic bb = "資管";
        Console.WriteLine($"dynamic: {bb}");
        Console.Read();
    }

    enum Day
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }
}