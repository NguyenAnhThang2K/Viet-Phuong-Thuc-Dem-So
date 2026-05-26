using System;

class Program
{
    static int DemKyTu(string str, char kyTu)
    {
        int count = 0;

        for (int i = 0; i < str.Length; i++)
        {
            if (str[i] == kyTu)
            {
                count++;
            }
        }

        return count;
    }

    static void Main(string[] args)
    {
        string chuoi = "Hoc tap va phat trien qua thoi gian";

        Console.WriteLine("Chuoi: \"" + chuoi + "\"");

        Console.Write("Nhap ky tu can dem: ");
        char kyTu = Convert.ToChar(Console.ReadLine());

        int ketQua = DemKyTu(chuoi, kyTu);

        Console.WriteLine("Ky tu '{0}' xuat hien {1} lan trong chuoi.", kyTu, ketQua);
    }
}
