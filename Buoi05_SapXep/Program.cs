using System;

class SinhVien
{
    public string MaSV;
    public string HoTen;
    public double Diem1, Diem2, Diem3;

    public double DiemTB()
    {
        return (Diem1 + Diem2 + Diem3) / 3;
    }

    public void Hien()
    {
        Console.WriteLine($"{MaSV,-8} {HoTen,-20} {Diem1,5} {Diem2,5} {Diem3,5}   TB: {DiemTB():F2}");
    }
}

class Program
{
    // Bài 1: Bubble Sort theo điểm trung bình, cao -> thấp
    static void SapXepTheoDiemTB(SinhVien[] ds, int n)
    {
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (ds[j].DiemTB() < ds[j + 1].DiemTB())
                {
                    SinhVien tam = ds[j];
                    ds[j] = ds[j + 1];
                    ds[j + 1] = tam;
                }
            }
        }
    }

    // Bài 2: Selection Sort theo họ tên (A -> Z), dùng string.CompareTo
    static void SapXepTheoHoTen(SinhVien[] ds, int n)
    {
        for (int i = 0; i < n - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < n; j++)
            {
                if (ds[j].HoTen.CompareTo(ds[min].HoTen) < 0)
                    min = j;
            }
            if (min != i)
            {
                SinhVien tam = ds[i];
                ds[i] = ds[min];
                ds[min] = tam;
            }
        }
    }

    static void HienDanhSach(SinhVien[] ds, int n)
    {
        for (int i = 0; i < n; i++)
            ds[i].Hien();
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Nhap so sinh vien: ");
        int n = int.Parse(Console.ReadLine());
        SinhVien[] ds = new SinhVien[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"--- Sinh vien {i + 1} ---");
            ds[i] = new SinhVien();
            Console.Write("Ma SV: ");
            ds[i].MaSV = Console.ReadLine();
            Console.Write("Ho ten: ");
            ds[i].HoTen = Console.ReadLine();
            Console.Write("Diem mon 1: ");
            ds[i].Diem1 = double.Parse(Console.ReadLine());
            Console.Write("Diem mon 2: ");
            ds[i].Diem2 = double.Parse(Console.ReadLine());
            Console.Write("Diem mon 3: ");
            ds[i].Diem3 = double.Parse(Console.ReadLine());
        }

        Console.WriteLine("\n=== Bai 1: Sap xep theo diem TB (cao -> thap) ===");
        SapXepTheoDiemTB(ds, n);
        HienDanhSach(ds, n);

        Console.WriteLine("\n=== Bai 2: Sap xep theo ho ten (A -> Z) ===");
        SapXepTheoHoTen(ds, n);
        HienDanhSach(ds, n);
    }
}